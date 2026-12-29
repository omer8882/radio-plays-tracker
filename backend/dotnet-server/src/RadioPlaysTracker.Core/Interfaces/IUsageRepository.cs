namespace RadioPlaysTracker.Core.Interfaces;

public interface IUsageRepository
{
    /// <summary>Adds one to today's total for this event and label.</summary>
    Task IncrementAsync(string eventName, string label, CancellationToken cancellationToken = default);
}
