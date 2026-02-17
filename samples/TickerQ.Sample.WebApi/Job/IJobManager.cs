namespace TickerQ.Sample.WebApi.Job
{
    public interface IJobManager
    {
        Task<Guid> EnqueueAsync<T>(T jobRequest) where T: BaseJobRequest;
    }
}
