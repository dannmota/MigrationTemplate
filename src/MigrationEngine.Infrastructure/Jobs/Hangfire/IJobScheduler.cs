using System.Linq.Expressions;

namespace MigrationEngine.Infrastructure.Jobs.Hangfire;

/// <summary>
/// Abstraction for scheduling background jobs.
/// </summary>
public interface IJobScheduler
{
    /// <summary>
    /// Enqueues a job for immediate execution.
    /// </summary>
    /// <typeparam name="T">The job type.</typeparam>
    /// <param name="methodCall">The method to execute.</param>
    /// <returns>The job ID.</returns>
    string Enqueue<T>(Expression<Action<T>> methodCall);

    /// <summary>
    /// Enqueues an async job for immediate execution.
    /// </summary>
    /// <typeparam name="T">The job type.</typeparam>
    /// <param name="methodCall">The method to execute.</param>
    /// <returns>The job ID.</returns>
    string Enqueue<T>(Expression<Func<T, Task>> methodCall);

    /// <summary>
    /// Schedules a job to run after a delay.
    /// </summary>
    /// <typeparam name="T">The job type.</typeparam>
    /// <param name="methodCall">The method to execute.</param>
    /// <param name="delay">The delay before execution.</param>
    /// <returns>The job ID.</returns>
    string Schedule<T>(Expression<Action<T>> methodCall, TimeSpan delay);

    /// <summary>
    /// Schedules an async job to run after a delay.
    /// </summary>
    /// <typeparam name="T">The job type.</typeparam>
    /// <param name="methodCall">The method to execute.</param>
    /// <param name="delay">The delay before execution.</param>
    /// <returns>The job ID.</returns>
    string Schedule<T>(Expression<Func<T, Task>> methodCall, TimeSpan delay);

    /// <summary>
    /// Schedules a job to run at a specific time.
    /// </summary>
    /// <typeparam name="T">The job type.</typeparam>
    /// <param name="methodCall">The method to execute.</param>
    /// <param name="enqueueAt">The time to execute.</param>
    /// <returns>The job ID.</returns>
    string Schedule<T>(Expression<Action<T>> methodCall, DateTimeOffset enqueueAt);

    /// <summary>
    /// Adds or updates a recurring job.
    /// </summary>
    /// <typeparam name="T">The job type.</typeparam>
    /// <param name="recurringJobId">The recurring job ID.</param>
    /// <param name="methodCall">The method to execute.</param>
    /// <param name="cronExpression">The CRON expression.</param>
    void AddOrUpdateRecurring<T>(string recurringJobId, Expression<Action<T>> methodCall, string cronExpression);

    /// <summary>
    /// Adds or updates an async recurring job.
    /// </summary>
    /// <typeparam name="T">The job type.</typeparam>
    /// <param name="recurringJobId">The recurring job ID.</param>
    /// <param name="methodCall">The method to execute.</param>
    /// <param name="cronExpression">The CRON expression.</param>
    void AddOrUpdateRecurring<T>(string recurringJobId, Expression<Func<T, Task>> methodCall, string cronExpression);

    /// <summary>
    /// Removes a recurring job.
    /// </summary>
    /// <param name="recurringJobId">The recurring job ID.</param>
    void RemoveRecurring(string recurringJobId);

    /// <summary>
    /// Triggers a recurring job immediately.
    /// </summary>
    /// <param name="recurringJobId">The recurring job ID.</param>
    void TriggerRecurring(string recurringJobId);

    /// <summary>
    /// Deletes a job.
    /// </summary>
    /// <param name="jobId">The job ID.</param>
    /// <returns>True if the job was deleted.</returns>
    bool Delete(string jobId);
}
