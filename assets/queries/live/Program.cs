using System.Collections.Concurrent;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Npgsql;

public static class Program {
    static string Connection = "";
    static readonly CommandLog Log = new();
    static readonly Dictionary<string,object> Results = new();
    static readonly Dictionary<string,string[]> Commands = new();
    static readonly Dictionary<string,JsonElement> Plans = new();
    static LabDb Db(int tenant=1) => new(new DbContextOptionsBuilder<LabDb>().UseNpgsql(Connection).AddInterceptors(Log).Options,tenant);
    static async Task<NpgsqlConnection> Open() { var c=new NpgsqlConnection(Connection); await c.OpenAsync(); return c; }
    static async Task<int> Sql(NpgsqlConnection c,string text,NpgsqlTransaction? tx=null) { Log.Record(text); await using var cmd=new NpgsqlCommand(text,c,tx); return await cmd.ExecuteNonQueryAsync(); }
    static async Task<object?> Scalar(NpgsqlConnection c,string text,NpgsqlTransaction? tx=null) { Log.Record(text); await using var cmd=new NpgsqlCommand(text,c,tx); var value=await cmd.ExecuteScalarAsync(); return value is DBNull?null:value; }
    static async Task<int> Number(string text) { await using var c=await Open(); return Convert.ToInt32(await Scalar(c,text)); }
    static async Task ResetAccounts() { await using var c=await Open(); await Sql(c,"UPDATE query_lab.accounts SET balance=100,version=1;"); }
    static async Task<JsonElement> Explain(string query,NpgsqlConnection? connection=null,NpgsqlTransaction? transaction=null) {
        if(connection==null) { await using var c=await Open(); return await Explain(query,c); }
        string text="EXPLAIN (ANALYZE,BUFFERS,FORMAT JSON) "+query; Log.Record(text);
        await using var cmd=new NpgsqlCommand(text,connection,transaction); var json=(string)(await cmd.ExecuteScalarAsync())!;
        using var doc=JsonDocument.Parse(json); return doc.RootElement.Clone();
    }
    static JsonElement PlanRoot(JsonElement p)=>p[0].GetProperty("Plan");
    static IEnumerable<JsonElement> Nodes(JsonElement n) { yield return n; if(n.TryGetProperty("Plans",out var children)) foreach(var ch in children.EnumerateArray()) foreach(var sub in Nodes(ch)) yield return sub; }
    static bool HasNode(JsonElement p,string type)=>Nodes(PlanRoot(p)).Any(n=>n.GetProperty("Node Type").GetString()==type);
    static async Task Run(string id,Func<Task<object>> body) {
        Log.Clear(); try { Results[id]=await body(); } catch(Exception e) { Results[id]=new { error=e.GetType().Name, message=e.Message }; }
        Commands[id]=Log.Texts.ToArray();
    }
    public static async Task Main(string[] args) {
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        Connection=Environment.GetEnvironmentVariable("KH_LAB_CONNECTION")??throw new Exception("Set KH_LAB_CONNECTION to a fresh disposable lab database.");
        if(!new NpgsqlConnectionStringBuilder(Connection).Database!.StartsWith("kh_interview_lab",StringComparison.Ordinal))
            throw new Exception("Use a disposable database named kh_interview_lab or kh_interview_lab_<suffix>.");
        await using(var c=await Open()) {
            await Sql(c,await File.ReadAllTextAsync(args[0]));
            await Sql(c,"""
              CREATE TABLE query_lab.notes(id integer PRIMARY KEY,customer_id integer NOT NULL REFERENCES query_lab.customers(id),text text NOT NULL);
              INSERT INTO query_lab.notes SELECT i,(i-1)/2+1,'note' FROM generate_series(1,10) i;
              CREATE TABLE query_lab.accounts(id integer PRIMARY KEY,balance numeric NOT NULL,version integer NOT NULL);
              INSERT INTO query_lab.accounts VALUES(1,100,1),(2,100,1);
              CREATE TABLE query_lab.jobs(id integer PRIMARY KEY,status text NOT NULL);
              INSERT INTO query_lab.jobs VALUES(1,'ready'),(2,'ready');
              CREATE TABLE query_lab.doctors(id integer PRIMARY KEY,on_call boolean NOT NULL);
              INSERT INTO query_lab.doctors VALUES(1,true),(2,true);
              CREATE TABLE query_lab.receipts(key text PRIMARY KEY,attempts integer NOT NULL);
              CREATE TABLE query_lab.tenant_records(id integer PRIMARY KEY,tenant_id integer NOT NULL,name text NOT NULL,is_deleted boolean NOT NULL);
              INSERT INTO query_lab.tenant_records VALUES(1,1,'one',false),(2,1,'hidden',true),(3,2,'two',false);
              CREATE TABLE query_lab.plan_orders(id integer PRIMARY KEY,customer_id integer NOT NULL,status text NOT NULL,total numeric NOT NULL,created_at timestamp NOT NULL);
              INSERT INTO query_lab.plan_orders SELECT i,i%1000,CASE WHEN i%10=0 THEN 'pending' ELSE 'paid' END,(i%500)+1,timestamp '2026-01-01'+i*interval '1 minute' FROM generate_series(1,100000) i;
              CREATE INDEX ix_plan_created ON query_lab.plan_orders(created_at);
              CREATE INDEX ix_plan_pending ON query_lab.plan_orders(customer_id,id) INCLUDE(total) WHERE status='pending';
              CREATE TABLE query_lab.plan_customers(id integer PRIMARY KEY);
              INSERT INTO query_lab.plan_customers SELECT i FROM generate_series(0,999) i;
              CREATE TABLE query_lab.plan_skew(id integer,bucket integer) WITH (autovacuum_enabled=false);
              INSERT INTO query_lab.plan_skew SELECT i,CASE WHEN i=1000 THEN 1 ELSE 0 END FROM generate_series(1,1000) i;
              ANALYZE query_lab.plan_skew;
              INSERT INTO query_lab.plan_skew SELECT i,1 FROM generate_series(1001,10000) i;
              """
            );
            await Sql(c,"VACUUM (ANALYZE) query_lab.plan_orders;");
            await Sql(c,"ANALYZE query_lab.plan_customers;");
        }
        await Run("lab-deferred-materialization",Deferred);
        await Run("lab-repeated-enumeration",Repeated);
        await Run("lab-first-single",FirstSingle);
        await Run("lab-empty-aggregates",Empty);
        await Run("lab-dictionary-duplicates",DictionaryKeys);
        await Run("lab-equality-comparer",Equality);
        await Run("lab-closure-capture",Closure);
        await Run("lab-streaming-buffering",Streaming);
        await Run("lab-zip-aggregate",ZipAggregate);
        await Run("lab-quantifiers-empty",Quantifiers);
        await Run("lab-ef-translation",Translation);
        await Run("lab-ef-nplusone",NPlusOne);
        await Run("lab-ef-split",Split);
        await Run("lab-ef-tracking",Tracking);
        await Run("lab-ef-cancellation",Cancellation);
        await Run("lab-ef-client-helper",ClientHelper);
        await Run("lab-ef-tenant-parameters",TenantParameters);
        await Run("lab-ef-compiled",Compiled);
        await Run("lab-upsert",Upsert);
        await Run("lab-update-returning",UpdateReturning);
        await Run("lab-optimistic-concurrency",Optimistic);
        await Run("lab-transaction-rollback",Rollback);
        await Run("lab-skip-locked",SkipLocked);
        await Run("lab-lost-update",LostUpdate);
        await Run("lab-deadlock",Deadlock);
        await Run("lab-serializable",Serializable);
        await Run("lab-isolation-snapshots",Isolation);
        await Run("lab-plan-sargability",Sargability);
        await Run("lab-plan-covering",Covering);
        await Run("lab-plan-statistics",Statistics);
        await Run("lab-plan-joins",JoinPlans);
        Console.WriteLine(JsonSerializer.Serialize(new { results=Results,sql=Commands,plans=Plans }));
    }

    // BEGIN lab-deferred-materialization
    static Task<object> Deferred() {
        var values=new List<int>{1,2,3}; var query=values.Where(x=>x>=2); var snapshot=query.ToArray();
        values.Add(4);
        return Task.FromResult<object>(new { deferred=query.ToArray(),snapshot });
    }
    // END lab-deferred-materialization
    // BEGIN lab-repeated-enumeration
    static Task<object> Repeated() {
        int visits=0; var query=new[]{1,2,3}.Where(x=>{visits++;return x>=2;});
        int first=query.Count(),second=query.Count(); int twice=visits;
        visits=0; var cached=query.ToArray(); int cachedFirst=cached.Length,cachedSecond=cached.Length;
        return Task.FromResult<object>(new { first,second,repeated_visits=twice,cached_visits=visits,cachedFirst,cachedSecond });
    }
    // END lab-repeated-enumeration
    // BEGIN lab-first-single
    static Task<object> FirstSingle() {
        int[] values=[7,7]; int first=values.First(); bool singleRejected=false;
        try { _=values.Single(); } catch(InvalidOperationException) { singleRejected=true; }
        int? absent=Array.Empty<int>().Select(x=>(int?)x).FirstOrDefault();
        return Task.FromResult<object>(new { first,single_rejected=singleRejected,absent });
    }
    // END lab-first-single
    // BEGIN lab-empty-aggregates
    static Task<object> Empty() {
        int[] empty=[]; bool averageRejected=false,minRejected=false;
        try { _=empty.Average(); } catch(InvalidOperationException) { averageRejected=true; }
        try { _=empty.Min(); } catch(InvalidOperationException) { minRejected=true; }
        return Task.FromResult<object>(new { sum=empty.Sum(),nullable_average=empty.Select(x=>(decimal?)x).Average(),average_rejected=averageRejected,min_rejected=minRejected });
    }
    // END lab-empty-aggregates
    // BEGIN lab-dictionary-duplicates
    static Task<object> DictionaryKeys() {
        var rows=new[]{(key:"A",value:10),(key:"A",value:20)};bool rejected=false;
        try { _=rows.ToDictionary(x=>x.key,x=>x.value); } catch(ArgumentException) { rejected=true; }
        var lookup=rows.ToLookup(x=>x.key,x=>x.value);
        var keepMaximum=rows.GroupBy(x=>x.key).ToDictionary(g=>g.Key,g=>g.Max(x=>x.value));
        return Task.FromResult<object>(new { duplicate_rejected=rejected,lookup_count=lookup["A"].Count(),maximum=keepMaximum["A"],missing_count=lookup["missing"].Count() });
    }
    // END lab-dictionary-duplicates
    // BEGIN lab-equality-comparer
    static Task<object> Equality() {
        string[] names=["SQL","sql","C#"];
        return Task.FromResult<object>(new { ordinal=names.Distinct(StringComparer.Ordinal).Count(),ignore_case=names.Distinct(StringComparer.OrdinalIgnoreCase).Count() });
    }
    // END lab-equality-comparer
    // BEGIN lab-closure-capture
    static Task<object> Closure() {
        int threshold=2; var values=new[]{1,2,3};var deferred=values.Where(x=>x>=threshold);
        int capturedThreshold=threshold;var stable=values.Where(x=>x>=capturedThreshold);
        threshold=3;
        return Task.FromResult<object>(new { deferred=deferred.ToArray(),stable=stable.ToArray() });
    }
    // END lab-closure-capture
    // BEGIN lab-streaming-buffering
    static Task<object> Streaming() {
        int visits=0;
        IEnumerable<int> Source() { foreach(int n in new[]{3,1,2}) { visits++;yield return n; } }
        int first=Source().Take(1).Single(),streamVisits=visits;
        visits=0;int sortedFirst=Source().OrderBy(x=>x).First();
        return Task.FromResult<object>(new { first,stream_visits=streamVisits,sorted_first=sortedFirst,sort_visits=visits });
    }
    // END lab-streaming-buffering
    // BEGIN lab-zip-aggregate
    static Task<object> ZipAggregate() {
        int[] quantities=[2,3,99];decimal[] prices=[10m,5m];
        var paired=quantities.Zip(prices,(q,p)=>q*p).ToArray();
        decimal total=paired.Aggregate(0m,(sum,value)=>sum+value);
        return Task.FromResult<object>(new { pairs=paired.Length,total,lengths_match=quantities.Length==prices.Length });
    }
    // END lab-zip-aggregate
    // BEGIN lab-quantifiers-empty
    static Task<object> Quantifiers() {
        int[] empty=[];
        return Task.FromResult<object>(new { any=empty.Any(),all_positive=empty.All(x=>x>0),exists_and_all=empty.Any()&&empty.All(x=>x>0) });
    }
    // END lab-quantifiers-empty

    // BEGIN lab-ef-translation
    static async Task<object> Translation() {
        await using var db=Db();
        var server=await db.Orders.Where(o=>o.Status=="paid"&&o.Total>=100m).OrderBy(o=>o.Id).Select(o=>o.Id).ToArrayAsync();
        var fetched=await db.Orders.AsNoTracking().ToArrayAsync();
        var client=fetched.Where(o=>o.Status=="paid"&&o.Total>=100m).OrderBy(o=>o.Id).Select(o=>o.Id).ToArray();
        return new { ids=server,client_fetched=fetched.Length,same=server.SequenceEqual(client) };
    }
    // END lab-ef-translation
    // BEGIN lab-ef-nplusone
    static async Task<object> NPlusOne() {
        await using var db=Db();Log.Clear();
        var customers=await db.Customers.AsNoTracking().OrderBy(c=>c.Id).ToArrayAsync();var counts=new List<int>();
        foreach(var c in customers) counts.Add(await db.Orders.CountAsync(o=>o.CustomerId==c.Id));
        int chatty=Log.Count;
        Log.Clear();var projected=await db.Customers.OrderBy(c=>c.Id).Select(c=>new { c.Id,Count=c.Orders.Count }).ToArrayAsync();
        return new { chatty_commands=chatty,projected_commands=Log.Count,counts=projected.Select(x=>x.Count).ToArray(),same=counts.SequenceEqual(projected.Select(x=>x.Count)) };
    }
    // END lab-ef-nplusone
    // BEGIN lab-ef-split
    static async Task<object> Split() {
        await using var single=Db();Log.Clear();
        var a=await single.Customers.Include(c=>c.Orders).Include(c=>c.Notes).AsSingleQuery().AsNoTracking().OrderBy(c=>c.Id).ToArrayAsync();
        int one=Log.Count;
        await using var split=Db();Log.Clear();
        var b=await split.Customers.Include(c=>c.Orders).Include(c=>c.Notes).AsSplitQuery().AsNoTracking().OrderBy(c=>c.Id).ToArrayAsync();
        return new { single_commands=one,split_commands=Log.Count,customers=b.Length,orders=b.Sum(c=>c.Orders.Count),notes=b.Sum(c=>c.Notes.Count),same=a.Select(c=>c.Orders.Count).SequenceEqual(b.Select(c=>c.Orders.Count)) };
    }
    // END lab-ef-split
    // BEGIN lab-ef-tracking
    static async Task<object> Tracking() {
        await using var tracked=Db();var a=await tracked.Customers.SingleAsync(c=>c.Id==1);var b=await tracked.Customers.SingleAsync(c=>c.Id==1);
        await using var plain=Db();var c=await plain.Customers.AsNoTracking().SingleAsync(c=>c.Id==1);var d=await plain.Customers.AsNoTracking().SingleAsync(c=>c.Id==1);
        await using var resolved=Db();var orders=await resolved.Orders.Include(o=>o.Customer).AsNoTrackingWithIdentityResolution().Where(o=>o.CustomerId==1).OrderBy(o=>o.Id).ToArrayAsync();
        return new { tracked_same=ReferenceEquals(a,b),tracked_entries=tracked.ChangeTracker.Entries().Count(),plain_same=ReferenceEquals(c,d),plain_entries=plain.ChangeTracker.Entries().Count(),resolved_same=ReferenceEquals(orders[0].Customer,orders[1].Customer),resolved_entries=resolved.ChangeTracker.Entries().Count() };
    }
    // END lab-ef-tracking
    // BEGIN lab-ef-cancellation
    static async Task<object> Cancellation() {
        bool cancelled=false;using var cts=new CancellationTokenSource(TimeSpan.FromMilliseconds(200));
        await using(var db=Db()) {
            try { await db.Database.ExecuteSqlRawAsync("SELECT pg_sleep(5)",cts.Token); } catch(OperationCanceledException) { cancelled=true; }
        }
        await using var fresh=Db();int count=0;
        await foreach(var item in fresh.Orders.AsNoTracking().OrderBy(o=>o.Id).AsAsyncEnumerable().WithCancellation(CancellationToken.None)) { if(++count==2)break; }
        bool closed=fresh.Database.GetDbConnection().State==ConnectionState.Closed;
        return new { cancelled,streamed=count,connection_closed=closed,orders=await fresh.Orders.CountAsync() };
    }
    // END lab-ef-cancellation
    static bool LocalEligible(decimal total)=>total>=100m;
    // BEGIN lab-ef-client-helper
    static async Task<object> ClientHelper() {
        await using var db=Db();bool rejected=false;Log.Clear();
        try { _=await db.Orders.Where(o=>LocalEligible(o.Total)).ToArrayAsync(); } catch(InvalidOperationException) { rejected=true; }
        int before=Log.Count;
        var ids=await db.Orders.Where(o=>o.Total>=100m).OrderBy(o=>o.Id).Select(o=>o.Id).ToArrayAsync();
        return new { rejected,commands_before_fix=before,ids };
    }
    // END lab-ef-client-helper
    // BEGIN lab-ef-tenant-parameters
    static async Task<object> TenantParameters() {
        await using var first=Db(1);await using var second=Db(2);
        var a=await first.TenantRecords.OrderBy(x=>x.Id).Select(x=>x.Id).ToArrayAsync();
        var b=await second.TenantRecords.OrderBy(x=>x.Id).Select(x=>x.Id).ToArrayAsync();
        string input="Ada' OR 1=1 --";
        int matches=await first.Customers.Where(c=>c.Name==input).CountAsync();
        return new { tenant_one=a,tenant_two=b,injection_matches=matches,all_rows=await first.TenantRecords.IgnoreQueryFilters().CountAsync() };
    }
    // END lab-ef-tenant-parameters
    // BEGIN lab-ef-compiled
    static async Task<object> Compiled() {
        var compiled=EF.CompileAsyncQuery((LabDb db,int customerId)=>db.Orders.Where(o=>o.CustomerId==customerId&&o.Status=="paid").OrderBy(o=>o.Id).Select(o=>o.Id));
        await using var db=Db();var a=new List<int>();await foreach(var id in compiled(db,1))a.Add(id);
        var b=new List<int>();await foreach(var id in compiled(db,3))b.Add(id);
        var ordinary=await db.Orders.Where(o=>o.CustomerId==1&&o.Status=="paid").OrderBy(o=>o.Id).Select(o=>o.Id).ToArrayAsync();
        return new { first=a.ToArray(),second=b.ToArray(),same=a.SequenceEqual(ordinary) };
    }
    // END lab-ef-compiled

    // BEGIN lab-upsert
    static async Task<object> Upsert() {
        await using var db=Db();string key="request-42";
        for(int i=0;i<2;i++) await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO query_lab.receipts(key,attempts) VALUES({key},1) ON CONFLICT(key) DO UPDATE SET attempts=query_lab.receipts.attempts+1");
        return new { receipts=await Number("SELECT count(*) FROM query_lab.receipts"),attempts=await Number("SELECT attempts FROM query_lab.receipts WHERE key='request-42'") };
    }
    // END lab-upsert
    // BEGIN lab-update-returning
    static async Task<object> UpdateReturning() {
        await ResetAccounts();await using var db=Db();var tracked=await db.Accounts.SingleAsync(a=>a.Id==1);
        int affected=await db.Accounts.Where(a=>a.Id==1&&a.Version==1).ExecuteUpdateAsync(s=>s.SetProperty(a=>a.Balance,a=>a.Balance+10).SetProperty(a=>a.Version,a=>a.Version+1));
        decimal stale=tracked.Balance;await db.Entry(tracked).ReloadAsync();
        await using var c=await Open();var returned=Convert.ToDecimal(await Scalar(c,"UPDATE query_lab.accounts SET balance=balance+5 WHERE id=1 AND version=2 RETURNING balance"));
        return new { affected,tracked_before_reload=stale,reloaded=tracked.Balance,returned };
    }
    // END lab-update-returning
    // BEGIN lab-optimistic-concurrency
    static async Task<object> Optimistic() {
        await ResetAccounts();await using var first=Db();await using var second=Db();
        var a=await first.Accounts.SingleAsync(x=>x.Id==1);var b=await second.Accounts.SingleAsync(x=>x.Id==1);
        a.Balance+=10;a.Version++;await first.SaveChangesAsync();
        b.Balance+=20;b.Version++;bool rejected=false;
        try { await second.SaveChangesAsync(); } catch(DbUpdateConcurrencyException) { rejected=true; }
        await using var check=Db();var saved=await check.Accounts.AsNoTracking().SingleAsync(x=>x.Id==1);
        return new { stale_rejected=rejected,balance=saved.Balance,version=saved.Version };
    }
    // END lab-optimistic-concurrency
    // BEGIN lab-transaction-rollback
    static async Task<object> Rollback() {
        await ResetAccounts();await using var db=Db();await using var tx=await db.Database.BeginTransactionAsync();
        await db.Accounts.Where(a=>a.Id==1).ExecuteUpdateAsync(s=>s.SetProperty(a=>a.Balance,a=>a.Balance-30));
        await db.Accounts.Where(a=>a.Id==2).ExecuteUpdateAsync(s=>s.SetProperty(a=>a.Balance,a=>a.Balance+30));
        await tx.RollbackAsync();var balances=await db.Accounts.OrderBy(a=>a.Id).Select(a=>a.Balance).ToArrayAsync();
        return new { balances,total=balances.Sum() };
    }
    // END lab-transaction-rollback
    // BEGIN lab-skip-locked
    static async Task<object> SkipLocked() {
        await using var a=await Open();await using var b=await Open();await using var ta=await a.BeginTransactionAsync();await using var tb=await b.BeginTransactionAsync();
        const string claim="SELECT id FROM query_lab.jobs WHERE status='ready' ORDER BY id FOR UPDATE SKIP LOCKED LIMIT 1";
        int first=Convert.ToInt32(await Scalar(a,claim,ta));int second=Convert.ToInt32(await Scalar(b,claim,tb));
        await Sql(a,$"UPDATE query_lab.jobs SET status='claimed' WHERE id={first}",ta);await Sql(b,$"UPDATE query_lab.jobs SET status='claimed' WHERE id={second}",tb);
        await ta.CommitAsync();await tb.CommitAsync();return new { first,second,distinct=first!=second };
    }
    // END lab-skip-locked
    // BEGIN lab-lost-update
    static async Task<object> LostUpdate() {
        await ResetAccounts();await using var a=await Open();await using var b=await Open();
        int staleA=Convert.ToInt32(await Scalar(a,"SELECT balance FROM query_lab.accounts WHERE id=1"));
        int staleB=Convert.ToInt32(await Scalar(b,"SELECT balance FROM query_lab.accounts WHERE id=1"));
        await Sql(a,$"UPDATE query_lab.accounts SET balance={staleA+10} WHERE id=1");await Sql(b,$"UPDATE query_lab.accounts SET balance={staleB+10} WHERE id=1");
        int lost=await Number("SELECT balance FROM query_lab.accounts WHERE id=1");
        await ResetAccounts();await Task.WhenAll(Sql(a,"UPDATE query_lab.accounts SET balance=balance+10 WHERE id=1"),Sql(b,"UPDATE query_lab.accounts SET balance=balance+10 WHERE id=1"));
        return new { stale_write_balance=lost,atomic_balance=await Number("SELECT balance FROM query_lab.accounts WHERE id=1") };
    }
    // END lab-lost-update
    // BEGIN lab-deadlock
    static async Task<object> Deadlock() {
        await ResetAccounts();await using var a=await Open();await using var b=await Open();await using var ta=await a.BeginTransactionAsync();await using var tb=await b.BeginTransactionAsync();
        await Sql(a,"SET LOCAL deadlock_timeout='100ms';UPDATE query_lab.accounts SET balance=balance+1 WHERE id=1",ta);
        await Sql(b,"SET LOCAL deadlock_timeout='100ms';UPDATE query_lab.accounts SET balance=balance+1 WHERE id=2",tb);
        async Task<string> Finish(NpgsqlConnection c,NpgsqlTransaction tx,int target) {
            try { await Sql(c,$"UPDATE query_lab.accounts SET balance=balance+1 WHERE id={target}",tx);await tx.CommitAsync();return "committed"; }
            catch(PostgresException e) when(e.SqlState=="40P01") { await tx.RollbackAsync();return e.SqlState; }
        }
        var outcomes=await Task.WhenAll(Finish(a,ta,2),Finish(b,tb,1));
        return new { committed=outcomes.Count(x=>x=="committed"),deadlock_victims=outcomes.Count(x=>x=="40P01"),total=await Number("SELECT sum(balance) FROM query_lab.accounts") };
    }
    // END lab-deadlock
    // BEGIN lab-serializable
    static async Task<object> Serializable() {
        await using var a=await Open();await using var b=await Open();await using var ta=await a.BeginTransactionAsync(IsolationLevel.Serializable);await using var tb=await b.BeginTransactionAsync(IsolationLevel.Serializable);
        int seenA=Convert.ToInt32(await Scalar(a,"SELECT count(*) FROM query_lab.doctors WHERE on_call",ta));
        int seenB=Convert.ToInt32(await Scalar(b,"SELECT count(*) FROM query_lab.doctors WHERE on_call",tb));
        async Task<string> Finish(NpgsqlConnection c,NpgsqlTransaction tx,int id) {
            try { await Sql(c,$"UPDATE query_lab.doctors SET on_call=false WHERE id={id}",tx);await tx.CommitAsync();return "committed"; }
            // A failed COMMIT can already complete the transaction. Its outer
            // await-using scope disposes/rolls back any still-open transaction.
            catch(PostgresException e) when(e.SqlState=="40001") { return e.SqlState; }
        }
        var outcomes=await Task.WhenAll(Finish(a,ta,1),Finish(b,tb,2));
        return new { both_saw_two=seenA==2&&seenB==2,committed=outcomes.Count(x=>x=="committed"),serialization_failures=outcomes.Count(x=>x=="40001"),on_call=await Number("SELECT count(*) FROM query_lab.doctors WHERE on_call") };
    }
    // END lab-serializable
    // BEGIN lab-isolation-snapshots
    static async Task<object> Isolation() {
        async Task<int[]> Observe(IsolationLevel level) {
            await ResetAccounts();await using var a=await Open();await using var b=await Open();await using var tx=await a.BeginTransactionAsync(level);
            int before=Convert.ToInt32(await Scalar(a,"SELECT balance FROM query_lab.accounts WHERE id=1",tx));
            await Sql(b,"UPDATE query_lab.accounts SET balance=balance+1 WHERE id=1");
            int after=Convert.ToInt32(await Scalar(a,"SELECT balance FROM query_lab.accounts WHERE id=1",tx));await tx.RollbackAsync();return [before,after];
        }
        return new { read_committed=await Observe(IsolationLevel.ReadCommitted),repeatable_read=await Observe(IsolationLevel.RepeatableRead) };
    }
    // END lab-isolation-snapshots

    // BEGIN lab-plan-sargability
    static async Task<object> Sargability() {
        const string bad="SELECT id FROM query_lab.plan_orders WHERE date_trunc('day',created_at)=timestamp '2026-01-02'";
        const string good="SELECT id FROM query_lab.plan_orders WHERE created_at>=timestamp '2026-01-02' AND created_at<timestamp '2026-01-03'";
        var a=await Explain(bad);var b=await Explain(good);Plans["sargability_before"]=a;Plans["sargability_after"]=b;
        return new { before_rows=await Number("SELECT count(*) FROM ("+bad+") q"),after_rows=await Number("SELECT count(*) FROM ("+good+") q"),before_scan=PlanRoot(a).GetProperty("Node Type").GetString(),after_index=Nodes(PlanRoot(b)).Any(n=>n.TryGetProperty("Index Name",out var x)&&x.GetString()=="ix_plan_created") };
    }
    // END lab-plan-sargability
    // BEGIN lab-plan-covering
    static async Task<object> Covering() {
        const string q="SELECT total FROM query_lab.plan_orders WHERE customer_id=40 AND status='pending' ORDER BY id";
        var plan=await Explain(q);Plans["covering"]=plan;
        await using var c=await Open();decimal total=Convert.ToDecimal(await Scalar(c,"SELECT sum(total) FROM ("+q+") q"));
        return new { rows=await Number("SELECT count(*) FROM ("+q+") q"),total,index_only=HasNode(plan,"Index Only Scan") };
    }
    // END lab-plan-covering
    // BEGIN lab-plan-statistics
    static async Task<object> Statistics() {
        const string q="SELECT * FROM query_lab.plan_skew WHERE bucket=1";
        var before=await Explain(q);await using(var c=await Open()) await Sql(c,"ANALYZE query_lab.plan_skew");var after=await Explain(q);
        Plans["statistics_before"]=before;Plans["statistics_after"]=after;
        double actual=PlanRoot(after).GetProperty("Actual Rows").GetDouble(),oldEstimate=PlanRoot(before).GetProperty("Plan Rows").GetDouble(),newEstimate=PlanRoot(after).GetProperty("Plan Rows").GetDouble();
        return new { actual_rows=(int)actual,estimate_improved=Math.Abs(newEstimate-actual)<Math.Abs(oldEstimate-actual) };
    }
    // END lab-plan-statistics
    // BEGIN lab-plan-joins
    static async Task<object> JoinPlans() {
        const string q="SELECT o.id FROM query_lab.plan_orders o JOIN query_lab.plan_customers c ON c.id=o.customer_id WHERE o.id<=100";
        var observed=new List<string>();var counts=new List<int>();
        foreach(string mode in new[]{"nested","hash","merge"}) {
            await using var c=await Open();await using var tx=await c.BeginTransactionAsync();
            await Sql(c,$"SET LOCAL enable_nestloop={(mode=="nested"?"on":"off")};SET LOCAL enable_hashjoin={(mode=="hash"?"on":"off")};SET LOCAL enable_mergejoin={(mode=="merge"?"on":"off")}",tx);
            var p=await Explain(q,c,tx);Plans["join_"+mode]=p;
            observed.Add(Nodes(PlanRoot(p)).Select(n=>n.GetProperty("Node Type").GetString()!).First(x=>x is "Nested Loop" or "Hash Join" or "Merge Join"));
            counts.Add(Convert.ToInt32(await Scalar(c,"SELECT count(*) FROM ("+q+") q",tx)));await tx.RollbackAsync();
        }
        return new { counts=counts.ToArray(),observed=observed.ToArray() };
    }
    // END lab-plan-joins
}

public class CommandLog:DbCommandInterceptor {
    public ConcurrentQueue<string> Texts {get;}=new();public int Count=>Texts.Count;
    public void Record(string text)=>Texts.Enqueue(text);
    public void Clear(){while(Texts.TryDequeue(out _)){} }
    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand c,CommandEventData e,InterceptionResult<DbDataReader> r,CancellationToken ct=default){Record(c.CommandText);return ValueTask.FromResult(r);}
    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand c,CommandEventData e,InterceptionResult<int> r,CancellationToken ct=default){Record(c.CommandText);return ValueTask.FromResult(r);}
    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(DbCommand c,CommandEventData e,InterceptionResult<object> r,CancellationToken ct=default){Record(c.CommandText);return ValueTask.FromResult(r);}
}
public class LabDb(DbContextOptions<LabDb> options,int tenantId):DbContext(options) {
    public int TenantId {get;}=tenantId;
    public DbSet<Customer> Customers=>Set<Customer>();public DbSet<Purchase> Orders=>Set<Purchase>();
    public DbSet<Account> Accounts=>Set<Account>();public DbSet<TenantRecord> TenantRecords=>Set<TenantRecord>();
    protected override void OnModelCreating(ModelBuilder b) {
        b.HasDefaultSchema("query_lab");b.Entity<Customer>().ToTable("customers");b.Entity<Purchase>().ToTable("orders");b.Entity<Note>().ToTable("notes");b.Entity<Account>().ToTable("accounts");b.Entity<TenantRecord>().ToTable("tenant_records");
        b.Entity<Customer>().HasMany(c=>c.Orders).WithOne(o=>o.Customer).HasForeignKey(o=>o.CustomerId);
        b.Entity<Customer>().HasMany(c=>c.Notes).WithOne(n=>n.Customer).HasForeignKey(n=>n.CustomerId);
        b.Entity<Account>().Property(a=>a.Version).IsConcurrencyToken();
        b.Entity<TenantRecord>().HasQueryFilter(x=>x.TenantId==TenantId&&!x.IsDeleted);
        foreach(var entity in b.Model.GetEntityTypes())foreach(var prop in entity.GetProperties())prop.SetColumnName(Regex.Replace(prop.Name,"([a-z0-9])([A-Z])","$1_$2").ToLowerInvariant());
    }
}
public class Customer {public int Id{get;set;}public string Name{get;set;}="";public string City{get;set;}="";public List<Purchase> Orders{get;set;}=[];public List<Note> Notes{get;set;}=[];}
public class Purchase {public int Id{get;set;}public int CustomerId{get;set;}public DateOnly OrderedOn{get;set;}public decimal Total{get;set;}public string Status{get;set;}="";public Customer Customer{get;set;}=null!;}
public class Note {public int Id{get;set;}public int CustomerId{get;set;}public string Text{get;set;}="";public Customer Customer{get;set;}=null!;}
public class Account {public int Id{get;set;}public decimal Balance{get;set;}public int Version{get;set;}}
public class TenantRecord {public int Id{get;set;}public int TenantId{get;set;}public string Name{get;set;}="";public bool IsDeleted{get;set;}}
