using TickerQ.Utilities.Base;

namespace TickerQ.Sample.WebApi.MyJobs
{
    public class SayHelloTickerQHandler : SayHelloJobHandler
    {
        [TickerFunction(SayHelloJobRequest.JobName)]
        public async Task SayHelloAsync(TickerFunctionContext<SayHelloJobRequest> context, CancellationToken cancellationToken)
        {
            await base.HandleAsync(context.Request);
        }
    }
}
