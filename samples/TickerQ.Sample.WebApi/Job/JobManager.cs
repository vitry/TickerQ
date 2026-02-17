using TickerQ.Utilities;
using TickerQ.Utilities.Entities;
using TickerQ.Utilities.Interfaces.Managers;

namespace TickerQ.Sample.WebApi.Job
{
    public class JobManager : IJobManager
    {
        private readonly ITimeTickerManager<TimeTickerEntity> _manager;

        public JobManager(ITimeTickerManager<TimeTickerEntity> manager)
        {
            this._manager = manager;
        }
        public async Task<Guid> EnqueueAsync<T>(T jobRequest) where T : BaseJobRequest
        {
            var result = await _manager.AddAsync(new TimeTickerEntity
            {
                Function = typeof(T).Name.Replace("Request", ""),
                ExecutionTime = DateTime.UtcNow,
                Request = TickerHelper.CreateTickerRequest(jobRequest),
                Retries = 3,
                RetryIntervals = new[] { 60, 300, 900 }
            });

            if (!result.IsSucceeded) throw result.Exception;

            return result.Result.Id;
        }
    }
}
