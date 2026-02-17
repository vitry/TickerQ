using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TickerQ.Dashboard.DependencyInjection;
using TickerQ.DependencyInjection;
using TickerQ.EntityFrameworkCore.DbContextFactory;
using TickerQ.EntityFrameworkCore.DependencyInjection;
using TickerQ.Sample.WebApi.Job;
using TickerQ.Utilities.Base;
using TickerQ.Utilities.Entities;
using TickerQ.Utilities.Interfaces.Managers;

var builder = WebApplication.CreateBuilder(args);

// TickerQ setup with SQLite operational store (file-based)
builder.Services.AddTickerQ(options =>
{
    options.AddOperationalStore(efOptions =>
    {
        efOptions.UseTickerQDbContext<TickerQDbContext>(dbOptions =>
        {
            dbOptions.UseSqlite(
                "Data Source=tickerq-webapi.db",
                b => b.MigrationsAssembly("TickerQ.Sample.WebApi"));
        });
    });
    options.AddDashboard(dashboardOptions =>
    {
        dashboardOptions.SetBasePath("/dashboard");
        dashboardOptions.WithNoAuth();
    });
});
builder.Services.AddSingleton<IJobManager, JobManager>();

var app = builder.Build();

// Ensure TickerQ operational store schema is applied
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TickerQDbContext>();
    db.Database.Migrate();
}

// Activate TickerQ job processor (mirrors docs' minimal setup)
app.UseTickerQ();

// Minimal endpoint to schedule the sample job
app.MapPost("/schedule-sample", async (ITimeTickerManager<TimeTickerEntity> manager) =>
{
    var result = await manager.AddAsync(new TimeTickerEntity
    {
        Function = "WebApiSample_HelloWorld",
        ExecutionTime = DateTime.UtcNow.AddSeconds(5)
    });

    return Results.Ok(new { result.Result.Id, ScheduledFor = result.Result.ExecutionTime });
});

app.MapPost("/trigger", async (ITimeTickerManager<TimeTickerEntity> manager) =>
{
    var result = await manager.AddAsync(new TimeTickerEntity
    {
        Function = "WebApiSample_TriggerBatchJob",
        ExecutionTime = DateTime.UtcNow
    });

    return Results.Ok(new { result.Result.Id, ScheduledFor = result.Result.ExecutionTime });
});

app.MapPost("/job", async (IJobManager jobManager) =>
{
    var result = await jobManager.EnqueueAsync(new TickerQ.Sample.WebApi.MyJobs.SayHelloJobRequest
    {
        YourName = "Zhang Zi Kai"
    });

    return Results.Ok(new { result });
});

app.MapPost("/job2", async (IJobManager jobManager) =>
{
    var result = await jobManager.EnqueueAsync(new TickerQ.Sample.WebApi.MySecondJobs.SayHelloSecondJobRequest
    {
        YourName = "Zhang Zi Kai"
    });

    return Results.Ok(new { result });
});

app.Run();

// Simple sample job
public class SampleJobs
{
    private readonly ITimeTickerManager<TimeTickerEntity> _manager;

    public SampleJobs(ITimeTickerManager<TimeTickerEntity> manager)
    {
        this._manager = manager;
    }

    [TickerFunction("WebApiSample_HelloWorld")]
    public Task HelloWorldAsync(TickerFunctionContext context, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[WebApi] Hello from TickerQ! Id={context.Id}, ScheduledFor={context.ScheduledFor:O}");
        return Task.CompletedTask;
    }

    [TickerFunction("WebApiSample_TriggerBatchJob")]
    public async Task TriggerBatchJobAsync(TickerFunctionContext context, CancellationToken cancellationToken)
    {
        foreach (var i in Enumerable.Range(1, 2).ToList())
        {
            var result = await _manager.AddAsync(new TimeTickerEntity
            {
                Function = "WebApiSample_HelloWorld",
                ExecutionTime = DateTime.UtcNow.AddSeconds(5)
            });
        }
    }
}
