namespace TickerQ.Sample.WebApi.Job
{
    public interface IJobHandler<T> where T : class
    {
        Task HandleAsync(T job);
    }

    public interface IJobHandler
    {
        Task HandleAsync();
    }
}
