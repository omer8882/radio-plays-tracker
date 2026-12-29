namespace RadioPlaysTracker.Core.Models;

/// <summary>
/// How many times something happened on the site on one day (Israel time).
///
/// Deliberately a running total and not an event log: there is no row per visit,
/// and so nothing here that could identify, or be linked back to, a visitor. The
/// public privacy page promises exactly this. Adding an IP address, a user agent,
/// a session id or search text would break that promise.
/// </summary>
public class UsageCount
{
    public DateOnly Day { get; set; }
    public string Event { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public long Count { get; set; }
}
