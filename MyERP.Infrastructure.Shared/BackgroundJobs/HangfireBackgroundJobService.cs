using MyERP.BuildingBlocks.Application.Abstractions.Jobs;
using System.Linq.Expressions;

namespace MyERP.Infrastructure.Shared.BackgroundJobs
{

    /// <summary>
    /// پیاده‌سازی IBackgroundJobService با Hangfire.
    /// تمام وابستگی به Hangfire اینجا محصور شده — Application هیچ اطلاعی از Hangfire ندارد.
    /// </summary>
    public sealed class HangfireBackgroundJobService : IBackgroundJobService
    {
        //private readonly IBackgroundJobClient _client;
        //private readonly IRecurringJobManager _recurringJobManager;

        //public HangfireBackgroundJobService(
        //    IBackgroundJobClient client,
        //    IRecurringJobManager recurringJobManager)
        //{
        //    _client = client;
        //    _recurringJobManager = recurringJobManager;
        //}

        //public string Enqueue(Expression<Action> job) =>
        //    _client.Enqueue(job);

        //public string Enqueue<T>(Expression<Action<T>> job) =>
        //    _client.Enqueue(job);

        //public string Schedule(Expression<Action> job, TimeSpan delay) =>
        //    _client.Schedule(job, delay);

        //public string Schedule<T>(Expression<Action<T>> job, TimeSpan delay) =>
        //    _client.Schedule(job, delay);

        //public void AddOrUpdateRecurring(string jobId, Expression<Action> job, string cronExpression) =>
        //    _recurringJobManager.AddOrUpdate(jobId, job, cronExpression);

        //public void AddOrUpdateRecurring<T>(string jobId, Expression<Action<T>> job, string cronExpression) =>
        //    _recurringJobManager.AddOrUpdate(jobId, job, cronExpression);

        //public bool Delete(string jobId) =>
        //    BackgroundJob.Delete(jobId);

        //public bool Requeue(string jobId) =>
        //    BackgroundJob.Requeue(jobId);

        public string Enqueue(Expression<Func<Task>> job)
        {
            throw new NotImplementedException();
        }

        public string Schedule(Expression<Func<Task>> job, TimeSpan delay)
        {
            throw new NotImplementedException();
        }

        public void RemoveRecurring(string jobId)
        {
            throw new NotImplementedException();
        }

        public string Enqueue(Expression<Action> job)
        {
            throw new NotImplementedException();
        }

        public string Schedule(Expression<Action> job, TimeSpan delay)
        {
            throw new NotImplementedException();
        }

        public void AddOrUpdateRecurring(string jobId, Expression<Action> job, string cronExpression)
        {
            throw new NotImplementedException();
        }

        public string Enqueue<T>(Expression<Action<T>> job)
        {
            throw new NotImplementedException();
        }

        public string Schedule<T>(Expression<Action<T>> job, TimeSpan delay)
        {
            throw new NotImplementedException();
        }

        public void AddOrUpdateRecurring<T>(string jobId, Expression<Action<T>> job, string cronExpression)
        {
            throw new NotImplementedException();
        }

        public bool Delete(string jobId)
        {
            throw new NotImplementedException();
        }

        public bool Requeue(string jobId)
        {
            throw new NotImplementedException();
        }
    }

}
