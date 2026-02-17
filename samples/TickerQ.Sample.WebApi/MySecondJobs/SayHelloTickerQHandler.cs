using TickerQ.Utilities.Base;

namespace TickerQ.Sample.WebApi.MySecondJobs
{
    public partial class SayHelloSecondJobHandler
    {
        [TickerFunction(SayHelloSecondJobRequest.JobName)]
        public async Task SayHelloAsync(TickerFunctionContext<SayHelloSecondJobRequest> context, CancellationToken cancellationToken)
        {
            await this.HandleAsync(context.Request);
        }
    }
}
