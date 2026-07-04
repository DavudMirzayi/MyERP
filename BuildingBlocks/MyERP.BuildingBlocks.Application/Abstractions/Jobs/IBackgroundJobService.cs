using System.Linq.Expressions;

namespace MyERP.BuildingBlocks.Application.Abstractions.Jobs
{

    /// <summary>
    /// اینترفیس سرویس Background Job.
    /// پیاده‌سازی در Infrastructure از Hangfire استفاده می‌کند.
    /// </summary>
    public interface IBackgroundJobService
    {
        /// <summary>
        /// اجرای یک Job در پس‌زمینه (Fire and Forget).
        /// </summary>
        string Enqueue(Expression<Action> job);

        /// <summary>
        /// اجرای یک Job در پس‌زمینه با پشتیبانی از async.
        /// </summary>
        string Enqueue(Expression<Func<Task>> job);

        /// <summary>
        /// زمان‌بندی یک Job برای اجرا در آینده.
        /// </summary>
        string Schedule(Expression<Action> job, TimeSpan delay);

        /// <summary>
        /// زمان‌بندی یک Job برای اجرا در آینده با پشتیبانی از async.
        /// </summary>
        string Schedule(Expression<Func<Task>> job, TimeSpan delay);

        /// <summary>
        /// ثبت یک Recurring Job با Cron Expression.
        /// مثال: "0 8 * * *" = هر روز ساعت ۸ صبح
        /// </summary>
        void AddOrUpdateRecurring(string jobId, Expression<Action> job, string cronExpression);

        /// <summary>
        /// حذف یک Recurring Job.
        /// </summary>
        void RemoveRecurring(string jobId);


        /// <summary>اجرای فوری یک Job در پس‌زمینه (Fire-and-Forget)</summary>
  //      string Enqueue(Expression<Action> job);

        string Enqueue<T>(Expression<Action<T>> job);

        /// <summary>اجرای Job با تأخیر زمانی</summary>
    //    string Schedule(Expression<Action> job, TimeSpan delay);

        string Schedule<T>(Expression<Action<T>> job, TimeSpan delay);

        /// <summary>اجرای تکراری بر اساس Cron Expression</summary>
     //   void AddOrUpdateRecurring(string jobId, Expression<Action> job, string cronExpression);

        void AddOrUpdateRecurring<T>(string jobId, Expression<Action<T>> job, string cronExpression);

        /// <summary>حذف یک Job در صف</summary>
        bool Delete(string jobId);

        /// <summary>اجرای مجدد یک Job شکست‌خورده</summary>
        bool Requeue(string jobId);
    }

}
