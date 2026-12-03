using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

public static partial class Program {
    public static WebApplication BuildApi(bool fixture) {
        var builder=WebApplication.CreateBuilder(new WebApplicationOptions{EnvironmentName="Production"});
        builder.Logging.ClearProviders();builder.WebHost.UseUrls(fixture?"http://127.0.0.1:0":"http://0.0.0.0:8080");
        builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
        builder.Services.AddAuthentication("cookie").AddCookie("cookie",o=>{
            o.Cookie.Name="KH_AUTH";o.Cookie.HttpOnly=true;o.Cookie.SameSite=SameSiteMode.Lax;
            o.Events.OnRedirectToLogin=c=>{c.Response.StatusCode=401;return Task.CompletedTask;};
            o.Events.OnRedirectToAccessDenied=c=>{c.Response.StatusCode=403;return Task.CompletedTask;};
        });
        builder.Services.AddAuthorization();builder.Services.AddProblemDetails();builder.Services.AddExceptionHandler<SafeProblemHandler>();
        builder.Services.AddAntiforgery(o=>{o.HeaderName="X-CSRF";o.Cookie.Name="KH_CSRF";});
        builder.Services.AddCors(o=>o.AddPolicy("ui",p=>p.WithOrigins("https://ui.example.invalid").AllowCredentials().AllowAnyHeader().AllowAnyMethod()));
        builder.Services.AddSingleton<ApiState>();
        builder.Services.AddSingleton<InflightState>();
        var app=builder.Build();app.UseExceptionHandler();app.UseRouting();app.UseCors("ui");app.UseAuthentication();app.UseAuthorization();app.UseAntiforgery();
        app.MapGet("/health/live",()=>Results.Ok(new{status="alive"}));
        app.MapGet("/health/ready",(ApiState state)=>state.Ready?Results.Ok(new{status="ready"}):Results.StatusCode(503));
        app.Lifetime.ApplicationStopping.Register(()=>app.Services.GetRequiredService<ApiState>().Ready=false);
        // The serve mode is only a health/probe demonstration. Test sign-in routes
        // are never enabled there. A production app needs its real identity flow.
        if(!fixture)return app;
        app.MapPost("/_fixture/login/{tenant:int}",async(HttpContext ctx,int tenant)=>{
            var identity=new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,"fixture-user"),new Claim("tenant",tenant.ToString())],"cookie");
            await ctx.SignInAsync("cookie",new ClaimsPrincipal(identity));return Results.Ok();
        });
        app.MapGet("/_fixture/token",(HttpContext ctx,IAntiforgery anti)=>Results.Ok(new{token=anti.GetAndStoreTokens(ctx).RequestToken})).RequireAuthorization();
        app.MapGet("/_fixture/inflight",async(InflightState state)=>{state.Entered.TrySetResult();await state.Release.Task;return Results.Ok();});
        // BEGIN dotnet-problems-endpoint
        app.MapPost("/orders",(CreateOrder input)=>{
            if(string.IsNullOrWhiteSpace(input.Sku)||input.Quantity<=0)
                return Results.ValidationProblem(new Dictionary<string,string[]>{{"order",["SKU and positive quantity are required."]}});
            if(input.Sku=="sold-out")return Results.Problem(statusCode:409,title:"Inventory conflict");
            return Results.Created("/orders/7",new{id=7,input.Quantity});
        });
        app.MapGet("/failure",IResult ()=>throw new InvalidOperationException("INTERNAL_TEST_SECRET"));
        // END dotnet-problems-endpoint
        // BEGIN dotnet-resource-auth-endpoint
        app.MapGet("/orders/{id:int}",(int id,ClaimsPrincipal user)=>{
            int tenant=int.Parse(user.FindFirstValue("tenant")!);
            var found=new[]{new ScopedOrder(7,1),new ScopedOrder(8,2)}.SingleOrDefault(o=>o.Id==id&&o.Tenant==tenant);
            return found is null?Results.NotFound():Results.Ok(new{id=found.Id});
        }).RequireAuthorization();
        // END dotnet-resource-auth-endpoint
        // BEGIN dotnet-csrf-cors-endpoint
        app.MapPost("/cookie-change",async(HttpContext ctx,IAntiforgery anti,ApiState state)=>{
            try{await anti.ValidateRequestAsync(ctx);}catch(AntiforgeryValidationException){return Results.BadRequest();}
            state.Changes++;return Results.Ok(new{changes=state.Changes});
        }).RequireAuthorization();
        // END dotnet-csrf-cors-endpoint
        return app;
    }
    static async Task<ApiFixture> Api(){var app=BuildApi(true);await app.StartAsync();return new ApiFixture(app);}

    // BEGIN dotnet-problems
    static async Task<object> ProblemsCase() {
        await using var api=await Api();using var http=api.Client();
        using var invalid=await http.PostAsJsonAsync("/orders",new CreateOrder("",0));
        using var conflict=await http.PostAsJsonAsync("/orders",new CreateOrder("sold-out",1));
        using var failure=await http.GetAsync("/failure");
        var text=await failure.Content.ReadAsStringAsync();
        return new { invalid=(int)invalid.StatusCode,conflict=(int)conflict.StatusCode,failure=(int)failure.StatusCode,problem_json=failure.Content.Headers.ContentType?.MediaType=="application/problem+json",secret_exposed=text.Contains("INTERNAL_TEST_SECRET",StringComparison.Ordinal) };
    }
    // END dotnet-problems
    // BEGIN dotnet-resource-auth
    static async Task<object> ResourceCase() {
        await using var api=await Api();using var anonymous=api.Client();using var user=api.Client();
        using var denied=await anonymous.GetAsync("/orders/7");await user.PostAsync("/_fixture/login/1",null);
        using var own=await user.GetAsync("/orders/7");using var other=await user.GetAsync("/orders/8");
        return new { anonymous=(int)denied.StatusCode,own=(int)own.StatusCode,other_tenant=(int)other.StatusCode };
    }
    // END dotnet-resource-auth
    // BEGIN dotnet-csrf-cors
    static async Task<object> CsrfCase() {
        await using var api=await Api();using var http=api.Client();await http.PostAsync("/_fixture/login/1",null);
        using var missing=await http.PostAsync("/cookie-change",null);
        var token=await http.GetFromJsonAsync<TokenResponse>("/_fixture/token");
        using var request=new HttpRequestMessage(HttpMethod.Post,"/cookie-change");request.Headers.Add("X-CSRF",token!.Token);
        using var accepted=await http.SendAsync(request);
        async Task<bool> Cors(string origin){using var req=new HttpRequestMessage(HttpMethod.Options,"/cookie-change");req.Headers.Add("Origin",origin);req.Headers.Add("Access-Control-Request-Method","POST");using var response=await http.SendAsync(req);return response.Headers.Contains("Access-Control-Allow-Origin");}
        bool allowed=await Cors("https://ui.example.invalid"),untrusted=await Cors("https://untrusted.example.invalid");
        return new { without_token=(int)missing.StatusCode,with_token=(int)accepted.StatusCode,allowed_origin=allowed,untrusted_origin=untrusted,changes=api.App.Services.GetRequiredService<ApiState>().Changes };
    }
    // END dotnet-csrf-cors
    // BEGIN dotnet-worker-scope
    static async Task<object> WorkerCase() {
        var counts=new ScopeCounts();var services=new ServiceCollection();services.AddSingleton(counts);services.AddScoped<JobSession>();
        await using var root=services.BuildServiceProvider(new ServiceProviderOptions{ValidateScopes=true,ValidateOnBuild=true});
        bool rootRejected=false;try{_=root.GetRequiredService<JobSession>();}catch(InvalidOperationException){rootRejected=true;}
        var ids=new List<int>();
        for(int job=0;job<3;job++) { await using var scope=root.CreateAsyncScope();var session=scope.ServiceProvider.GetRequiredService<JobSession>();ids.Add(session.Id);await Task.Yield(); }
        return new { root_rejected=rootRejected,unique_scopes=ids.Distinct().Count(),disposed=counts.Disposed };
    }
    // END dotnet-worker-scope
    // BEGIN dotnet-http-resilience
    static async Task<object> HttpCase() {
        var fake=new TransientHandler();var services=new ServiceCollection();services.AddLogging();
        services.AddHttpClient("inventory").ConfigurePrimaryHttpMessageHandler(()=>fake).AddStandardResilienceHandler(o=>{
            o.Retry.MaxRetryAttempts=2;o.Retry.Delay=TimeSpan.FromMilliseconds(1);o.Retry.UseJitter=false;
            o.Retry.DisableForUnsafeHttpMethods();
        });
        await using var root=services.BuildServiceProvider();using var client=root.GetRequiredService<IHttpClientFactory>().CreateClient("inventory");
        using var read=await client.GetAsync("https://fixture.example.invalid/read");
        using var write=await client.PostAsync("https://fixture.example.invalid/write",null);
        using var cts=new CancellationTokenSource();cts.Cancel();bool cancelled=false;
        try{await client.GetAsync("https://fixture.example.invalid/read",cts.Token);}catch(OperationCanceledException){cancelled=true;}
        return new { read_status=(int)read.StatusCode,get_attempts=fake.Gets,post_status=(int)write.StatusCode,post_attempts=fake.Posts,cancelled };
    }
    // END dotnet-http-resilience
    // BEGIN dotnet-options-time
    static async Task<object> OptionsCase() {
        var builder=Host.CreateApplicationBuilder();builder.Logging.ClearProviders();
        builder.Services.AddOptions<ImportOptions>().Configure(o=>o.BatchSize=0).Validate(o=>o.BatchSize is >0 and <=1000,"Batch size outside supported range").ValidateOnStart();
        using var host=builder.Build();bool rejected=false;
        try{await host.StartAsync();}catch(OptionsValidationException){rejected=true;}
        var clock=new ManualClock(DateTimeOffset.Parse("2026-01-01T00:00:00Z"));var expires=clock.GetUtcNow().AddMinutes(5);
        bool before=clock.GetUtcNow()<expires;clock.Advance(TimeSpan.FromMinutes(5));bool atBoundary=clock.GetUtcNow()<expires;
        return new { startup_rejected=rejected,before_expiry=before,valid_at_expiry=atBoundary };
    }
    // END dotnet-options-time
    // BEGIN devops-probes
    static async Task<object> ProbesCase(){
        await using var api=await Api();using var http=api.Client();var state=api.App.Services.GetRequiredService<ApiState>();
        using var ready=await http.GetAsync("/health/ready");state.Ready=false;
        using var unavailable=await http.GetAsync("/health/ready");using var alive=await http.GetAsync("/health/live");
        state.Ready=true;var gate=api.App.Services.GetRequiredService<InflightState>();var pending=http.GetAsync("/_fixture/inflight");
        await gate.Entered.Task.WaitAsync(TimeSpan.FromSeconds(3));var stopping=api.App.StopAsync();bool drainReady=state.Ready;
        gate.Release.TrySetResult();using var completed=await pending;await stopping;
        return new{initial_ready=(int)ready.StatusCode,dependency_ready=(int)unavailable.StatusCode,liveness=(int)alive.StatusCode,drain_ready=drainReady,inflight_status=(int)completed.StatusCode};
    }
    // END devops-probes
}

public record CreateOrder(string Sku,int Quantity);
public record ScopedOrder(int Id,int Tenant);
public record TokenResponse(string Token);
public sealed class ApiState {public bool Ready=true;public int Changes;}
public sealed class InflightState {public TaskCompletionSource Entered=new(TaskCreationOptions.RunContinuationsAsynchronously);public TaskCompletionSource Release=new(TaskCreationOptions.RunContinuationsAsynchronously);}
public sealed class ApiFixture(WebApplication app):IAsyncDisposable {
    public WebApplication App=>app;
    public HttpClient Client()=>new(new HttpClientHandler{CookieContainer=new CookieContainer(),AllowAutoRedirect=false}){BaseAddress=new Uri(app.Urls.Single())};
    public async ValueTask DisposeAsync(){await app.StopAsync();await app.DisposeAsync();}
}
public sealed class SafeProblemHandler(IProblemDetailsService problems):IExceptionHandler {
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx,Exception error,CancellationToken ct){ctx.Response.StatusCode=500;return await problems.TryWriteAsync(new ProblemDetailsContext{HttpContext=ctx,ProblemDetails=new ProblemDetails{Status=500,Title="Unexpected server error"}});}
}
public sealed class ScopeCounts{public int Created,Disposed;}
public sealed class JobSession:IAsyncDisposable {readonly ScopeCounts counts;public int Id;public JobSession(ScopeCounts counts){this.counts=counts;Id=++counts.Created;}public ValueTask DisposeAsync(){counts.Disposed++;return ValueTask.CompletedTask;}}
public sealed class TransientHandler:HttpMessageHandler {
    public int Gets,Posts;
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token){token.ThrowIfCancellationRequested();if(request.Method==HttpMethod.Post){Posts++;return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));}Gets++;return Task.FromResult(new HttpResponseMessage(Gets<=2?HttpStatusCode.ServiceUnavailable:HttpStatusCode.OK));}
}
public sealed class ImportOptions{public int BatchSize{get;set;}=100;}
public sealed class ManualClock(DateTimeOffset now):TimeProvider{DateTimeOffset current=now;public override DateTimeOffset GetUtcNow()=>current;public void Advance(TimeSpan amount)=>current+=amount;}
