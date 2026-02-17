using TickerQ.Sample.WebApi.Job;

namespace TickerQ.Sample.WebApi.MyJobs
{
    public class SayHelloJobHandler : IJobHandler<SayHelloJobRequest>
    {
        public Task HandleAsync(SayHelloJobRequest job)
        {
            Console.WriteLine($"Wrap Job: Hello {job.YourName}");
            return Task.CompletedTask;
        }

    }

    public record SayHelloJobRequest : BaseJobRequest
    {
        public const string JobName = "SayHelloJob";
        public required string YourName { get; init; }
    }
}
