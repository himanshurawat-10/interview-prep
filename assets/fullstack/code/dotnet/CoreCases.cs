using System.Buffers;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Channels;
using System.Threading.RateLimiting;

public static partial class Program {
    // BEGIN csharp-equality
    static Task<object> EqualityCase() {
        var a=new Basket("A",[1,2]);var b=new Basket("A",[1,2]);
        var shallow=a with { };shallow.Items[0]=9;
        var immutableKey=new ProductKey(7,42);var cache=new Dictionary<ProductKey,string>{{immutableKey,"safe"}};
        var mutable=new MutableKey{Id=1};var broken=new Dictionary<MutableKey,string>{{mutable,"value"}};
        mutable.Id=2;
        return Task.FromResult<object>(new { record_equal=a==b,shared_array=ReferenceEquals(a.Items,shallow.Items),original_first=a.Items[0],stable_lookup=cache[new ProductKey(7,42)],mutated_key_found=broken.ContainsKey(mutable) });
    }
    // END csharp-equality
    // BEGIN csharp-disposal
    static async Task<object> DisposalCase() {
        int disposed=0;bool faultObserved=false;
        try { await using var lease=new AsyncLease(()=>disposed++);await Task.Yield();throw new InvalidOperationException("work failed"); }
        catch(InvalidOperationException){faultObserved=true;}
        var owner=new AsyncLease(()=>disposed++);await owner.DisposeAsync();await owner.DisposeAsync();
        return new { fault_observed=faultObserved,dispose_calls=disposed };
    }
    // END csharp-disposal
    // BEGIN csharp-pool
    static async Task<object> PoolCase() {
        var pool=new TrackingPool();byte[] rented=pool.Rent(16);byte[] owned;
        try {
            Encoding.UTF8.GetBytes("safe").CopyTo(rented,0);
            await Task.Yield(); // Memory<T> can cross this boundary; a Span<T> cannot be retained here.
            owned=rented.AsMemory(0,4).ToArray();
        }
        finally { pool.Return(rented,clearArray:true); }
        return new { copied=Encoding.UTF8.GetString(owned),returned=pool.Returns,cleared=pool.WasCleared };
    }
    // END csharp-pool
    // BEGIN csharp-channel
    static async Task<object> ChannelCase() {
        var queue=Channel.CreateBounded<int>(new BoundedChannelOptions(2){FullMode=BoundedChannelFullMode.Wait});
        await queue.Writer.WriteAsync(1);await queue.Writer.WriteAsync(2);
        var third=queue.Writer.WriteAsync(3).AsTask();bool backpressure=!third.IsCompleted;
        var consumed=new List<int>{await queue.Reader.ReadAsync()};await third;
        queue.Writer.Complete();await foreach(int item in queue.Reader.ReadAllAsync())consumed.Add(item);
        using var cancelled=new CancellationTokenSource();cancelled.Cancel();bool cancellation=false;
        var empty=Channel.CreateBounded<int>(1);
        try{await empty.Reader.ReadAsync(cancelled.Token);}catch(OperationCanceledException){cancellation=true;}
        return new { backpressure,consumed=consumed.ToArray(),completed=queue.Reader.Completion.IsCompletedSuccessfully,cancelled=cancellation };
    }
    // END csharp-channel
    // BEGIN csharp-singleflight
    static async Task<object> SingleFlightCase() {
        int competingFactories=0;var raw=new ConcurrentDictionary<string,int>();using var barrier=new Barrier(2);
        Task<int> Compete()=>Task.Factory.StartNew(()=>raw.GetOrAdd("key",_=>{Interlocked.Increment(ref competingFactories);barrier.SignalAndWait();return 1;}),CancellationToken.None,TaskCreationOptions.LongRunning,TaskScheduler.Default);
        await Task.WhenAll(Compete(),Compete());
        int loads=0;var release=new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var inFlight=new ConcurrentDictionary<string,Lazy<Task<int>>>();
        async Task<int> Get(){
            var entry=inFlight.GetOrAdd("key",_=>new Lazy<Task<int>>(()=>{Interlocked.Increment(ref loads);return release.Task;},LazyThreadSafetyMode.ExecutionAndPublication));
            try{return await entry.Value;}
            finally{((ICollection<KeyValuePair<string,Lazy<Task<int>>>>)inFlight).Remove(new("key",entry));}
        }
        Task<int>[] calls=Enumerable.Range(0,8).Select(_=>Get()).ToArray();release.SetResult(42);
        var values=await Task.WhenAll(calls);
        return new { competing_factories=competingFactories,stored_keys=raw.Count,coalesced_loads=loads,all_42=values.All(v=>v==42),inflight_after=inFlight.Count };
    }
    // END csharp-singleflight
    // BEGIN csharp-whenall
    static async Task<object> WhenAllCase() {
        var first=Task.FromException<int>(new InvalidOperationException("A"));var second=Task.FromException<int>(new ArgumentException("B"));
        Task<int[]> all=Task.WhenAll(first,second);bool caught=false;
        try{await all;}catch(Exception){caught=true;}
        using var cancel=new CancellationTokenSource();cancel.Cancel();var stopped=Task.WhenAll(Task.FromCanceled<int>(cancel.Token),Task.FromResult(1));
        try{await stopped;}catch(OperationCanceledException){}
        return new { caught,faults=all.Exception!.InnerExceptions.Count,all_faulted=all.IsFaulted,cancellation_only=stopped.IsCanceled };
    }
    // END csharp-whenall

    // BEGIN design-tenant-cache
    static Task<object> TenantCacheCase() {
        var wrong=new Dictionary<int,string>();wrong[42]="tenant-A";wrong[42]="tenant-B";
        var scoped=new Dictionary<ProductKey,string>{{new(1,42),"tenant-A"},{new(2,42),"tenant-B"}};
        return Task.FromResult<object>(new { wrong_a=wrong[42],correct_a=scoped[new(1,42)],correct_b=scoped[new(2,42)],entries=scoped.Count });
    }
    // END design-tenant-cache
    // BEGIN design-sharding
    static Task<object> ShardingCase() {
        string Owner(string key,string[] nodes)=>nodes.OrderByDescending(n=>System.Buffers.Binary.BinaryPrimitives.ReadUInt64BigEndian(SHA256.HashData(Encoding.UTF8.GetBytes(key+"|"+n)))).ThenBy(n=>n,StringComparer.Ordinal).First();
        string[] oldNodes=["A","B","C"],newNodes=["A","B","C","D"];
        var routing=Enumerable.Range(0,100).Select(i=>new { before=Owner("key"+i,oldNodes),after=Owner("key"+i,newNodes) }).ToArray();
        var moved=routing.Where(x=>x.before!=x.after).ToArray();
        return Task.FromResult<object>(new { examined=routing.Length,moved_only_to_new=moved.All(x=>x.after=="D"),some_moved=moved.Length>0,some_stable=moved.Length<100 });
    }
    // END design-sharding
    // BEGIN design-saga
    static Task<object> SagaCase() {
        var saga=new BookingSaga();saga.Apply("reserve-1","reserved");saga.Apply("decline-1","declined");
        saga.Apply("release-1","released");saga.Apply("release-1","released");
        return Task.FromResult<object>(new { state=saga.State,reservations=saga.Reservations,release_effects=saga.Releases,accepted_events=saga.Seen.Count });
    }
    // END design-saga
    // BEGIN design-capacity
    static Task<object> CapacityCase() {
        decimal averageRps=10_000_000m/86_400m,peak=averageRps*10,concurrency=peak*0.2m;
        decimal backlog=(120m-100m)*600m,drainSeconds=backlog/(100m-80m);
        decimal monthlyBudgetMinutes=30m*24m*60m*(1m-0.999m);
        return Task.FromResult<object>(new { peak_rps=Math.Round(peak,2),mean_inflight=Math.Round(concurrency,2),backlog,drain_seconds=drainSeconds,error_budget_minutes=monthlyBudgetMinutes });
    }
    // END design-capacity
    // BEGIN design-quorum
    static Task<object> QuorumCase() {
        int[][] pairs=[[1,2],[1,3],[2,3]];int[][] singles=[[1],[2],[3]];
        bool twoOverlap=pairs.All(read=>pairs.All(write=>read.Intersect(write).Any()));
        bool oneCanMiss=singles.Any(read=>singles.Any(write=>!read.Intersect(write).Any()));
        return Task.FromResult<object>(new { n=3,r=2,w=2,all_quorums_overlap=twoOverlap,singletons_can_miss=oneCanMiss });
    }
    // END design-quorum

    // BEGIN scenario-safe-logs
    static Task<object> LogsCase() {
        var incoming=new Dictionary<string,string>{{"Authorization","Bearer FAKE_SECRET"},{"password","FAKE_PASSWORD"},{"email","private@example.invalid"}};
        var safe=new { request_id="r-1",method="POST",route="/orders/{id}",status=409,elapsed_ms=25 };
        string json=System.Text.Json.JsonSerializer.Serialize(safe);
        return Task.FromResult<object>(new { fields=5,no_secret=incoming.Values.All(v=>!json.Contains(v,StringComparison.Ordinal)),has_route_template=json.Contains("/orders/{id}",StringComparison.Ordinal) });
    }
    // END scenario-safe-logs
    // BEGIN scenario-fencing
    static Task<object> FenceCase() {
        var sink=new FencedSink();bool fresh=sink.Write(42,"op-B","new");bool stale=sink.Write(41,"op-A","old");bool duplicate=sink.Write(42,"op-B","new");
        return Task.FromResult<object>(new { fresh,stale,duplicate,value=sink.Value,fence=sink.Fence,effects=sink.Effects });
    }
    // END scenario-fencing
    // BEGIN scenario-quotas
    static Task<object> QuotaCase() {
        using var limiter=PartitionedRateLimiter.Create<string,string>(tenant=>RateLimitPartition.GetFixedWindowLimiter(tenant,_=>new FixedWindowRateLimiterOptions{PermitLimit=2,Window=TimeSpan.FromMinutes(1),QueueLimit=0,AutoReplenishment=false}));
        using var a1=limiter.AttemptAcquire("tenant-A");using var a2=limiter.AttemptAcquire("tenant-A");using var a3=limiter.AttemptAcquire("tenant-A");using var b1=limiter.AttemptAcquire("tenant-B");
        return Task.FromResult<object>(new { first=a1.IsAcquired,second=a2.IsAcquired,third=a3.IsAcquired,other_tenant=b1.IsAcquired });
    }
    // END scenario-quotas
    // BEGIN scenario-webhooks
    static Task<object> WebhookCase() {
        byte[] secret=SHA256.HashData(Encoding.UTF8.GetBytes("LOCAL_TEST_ONLY_KEY"));byte[] body=Encoding.UTF8.GetBytes("{\"id\":\"event-1\",\"amount\":10}");
        var now=DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);var verifier=new WebhookVerifier(secret,now);
        string Signature(long timestamp,byte[] payload)=>Convert.ToHexString(HMACSHA256.HashData(secret,Encoding.UTF8.GetBytes(timestamp+".").Concat(payload).ToArray()));
        long ts=now.ToUnixTimeSeconds();string signature=Signature(ts,body);
        bool valid=verifier.Accept(ts,body,signature);bool replay=verifier.Accept(ts,body,signature);
        bool changed=verifier.Accept(ts,Encoding.UTF8.GetBytes("tampered"),signature);
        bool expired=verifier.Accept(ts-600,body,Signature(ts-600,body));
        return Task.FromResult<object>(new { valid,replay,changed,expired });
    }
    // END scenario-webhooks
    // BEGIN scenario-replay
    static Task<object> ReplayCase() {
        int[] retained=[3,4,5];
        (bool snapshot,int[] events) Resume(int last)=>last<retained[0]-1?(true,[]):(false,retained.Where(id=>id>last).ToArray());
        var recent=Resume(2);var old=Resume(1);
        return Task.FromResult<object>(new { recent_snapshot=recent.snapshot,recent_events=recent.events,old_requires_snapshot=old.snapshot,old_events=old.events.Length });
    }
    // END scenario-replay
    // BEGIN scenario-network
    static Task<object> NetworkCase() {
        string Classify(Exception e,bool callerCancelled)=>e switch {
            OperationCanceledException=>callerCancelled?"caller-cancelled":"deadline-or-transport-timeout",
            HttpRequestException { InnerException:SocketException { SocketErrorCode:SocketError.HostNotFound } }=>"dns",
            HttpRequestException { InnerException:AuthenticationException }=>"tls",
            HttpRequestException { StatusCode:HttpStatusCode.ServiceUnavailable }=>"dependency-503",
            _=>"inspect-trace" };
        return Task.FromResult<object>(new { dns=Classify(new HttpRequestException("lookup",new SocketException((int)SocketError.HostNotFound)),false),tls=Classify(new HttpRequestException("handshake",new AuthenticationException()),false),caller=Classify(new OperationCanceledException(),true),timeout=Classify(new OperationCanceledException(),false),service=Classify(new HttpRequestException("unavailable",null,HttpStatusCode.ServiceUnavailable),false) });
    }
    // END scenario-network
}

public record Basket(string Id,int[] Items);
public readonly record struct ProductKey(int Tenant,int Id);
public sealed class MutableKey { public int Id{get;set;}public override bool Equals(object? o)=>o is MutableKey k&&k.Id==Id;public override int GetHashCode()=>Id; }
public sealed class AsyncLease(Action dispose):IAsyncDisposable { int disposed;public async ValueTask DisposeAsync(){if(Interlocked.Exchange(ref disposed,1)==0){await Task.Yield();dispose();}} }
public sealed class TrackingPool:ArrayPool<byte> { public int Returns;public bool WasCleared;public override byte[] Rent(int size)=>new byte[size];public override void Return(byte[] array,bool clearArray=false){if(clearArray)Array.Clear(array);WasCleared=array.All(b=>b==0);Returns++;} }
public sealed class BookingSaga {
    public string State="created";public int Reservations,Releases;public HashSet<string> Seen=[];
    public void Apply(string id,string kind){if(!Seen.Add(id))return;switch((State,kind)){case("created","reserved"):Reservations++;State="reserved";break;case("reserved","declined"):State="compensating";break;case("compensating","released"):Reservations--;Releases++;State="cancelled";break;default:throw new InvalidOperationException("Unexpected transition");}}
}
public sealed class FencedSink {
    public long Fence;public int Effects;public string Value="";readonly HashSet<string> operations=[];
    public bool Write(long token,string operation,string value){if(token<Fence||!operations.Add(operation))return false;Fence=token;Value=value;Effects++;return true;}
}
public sealed class WebhookVerifier(byte[] key,DateTimeOffset now) {
    readonly HashSet<string> seen=[];
    public bool Accept(long timestamp,byte[] raw,string signature){
        long current=now.ToUnixTimeSeconds();
        if(raw.Length>64*1024||signature.Length!=64||timestamp<current-300||timestamp>current+300)return false;
        byte[] supplied;try{supplied=Convert.FromHexString(signature);}catch(FormatException){return false;}
        var bytes=Encoding.UTF8.GetBytes(timestamp+".").Concat(raw).ToArray();var expected=HMACSHA256.HashData(key,bytes);
        if(!CryptographicOperations.FixedTimeEquals(expected,supplied))return false;
        try{using var doc=System.Text.Json.JsonDocument.Parse(raw);
            if(!doc.RootElement.TryGetProperty("id",out var id)||id.ValueKind!=System.Text.Json.JsonValueKind.String)return false;
            string? eventId=id.GetString();return !string.IsNullOrWhiteSpace(eventId)&&seen.Add(eventId);
        }catch(System.Text.Json.JsonException){return false;}
    }
}
