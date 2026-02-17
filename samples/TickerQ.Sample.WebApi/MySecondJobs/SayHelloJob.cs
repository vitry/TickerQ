using TickerQ.Sample.WebApi.Job;

namespace TickerQ.Sample.WebApi.MySecondJobs
{
    public partial class SayHelloSecondJobHandler : IJobHandler<SayHelloSecondJobRequest>
    {
        public Task HandleAsync(SayHelloSecondJobRequest job)
        {
            Console.WriteLine($"Wrap Job Second: Hello {job.YourName}");
            return Task.CompletedTask;
        }
    }

    public record SayHelloSecondJobRequest : BaseJobRequest
    {
        public SayHelloSecondJobRequest() { }

        public const string JobName = "SayHelloSecondJob";
        public required string YourName { get; init; }
    }
}
