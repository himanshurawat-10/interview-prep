using System.Text.Json;

public static partial class Program {
    static readonly Dictionary<string,object> Outcomes=new();
    static async Task Case(string id,Func<Task<object>> run) {
        try { Outcomes[id]=await run(); }
        catch(Exception e) { Outcomes[id]=new { error=e.GetType().Name,message=e.Message,stack=e.StackTrace }; }
    }
    public static async Task Main(string[] args) {
        if(args.Contains("--serve")) { await using var app=BuildApi(false);await app.RunAsync();return; }
        await Case("csharp-equality",EqualityCase);
        await Case("csharp-disposal",DisposalCase);
        await Case("csharp-pool",PoolCase);
        await Case("csharp-channel",ChannelCase);
        await Case("csharp-singleflight",SingleFlightCase);
        await Case("csharp-whenall",WhenAllCase);
        await Case("dotnet-problems",ProblemsCase);
        await Case("dotnet-resource-auth",ResourceCase);
        await Case("dotnet-csrf-cors",CsrfCase);
        await Case("dotnet-worker-scope",WorkerCase);
        await Case("dotnet-http-resilience",HttpCase);
        await Case("dotnet-options-time",OptionsCase);
        await Case("devops-probes",ProbesCase);
        await Case("design-tenant-cache",TenantCacheCase);
        await Case("design-sharding",ShardingCase);
        await Case("design-saga",SagaCase);
        await Case("design-capacity",CapacityCase);
        await Case("design-quorum",QuorumCase);
        await Case("scenario-safe-logs",LogsCase);
        await Case("scenario-fencing",FenceCase);
        await Case("scenario-quotas",QuotaCase);
        await Case("scenario-webhooks",WebhookCase);
        await Case("scenario-replay",ReplayCase);
        await Case("scenario-network",NetworkCase);
        Console.WriteLine("KH_RESULTS:"+JsonSerializer.Serialize(Outcomes));
    }
}
