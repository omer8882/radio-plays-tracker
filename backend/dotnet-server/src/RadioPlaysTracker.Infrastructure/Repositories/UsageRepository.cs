using Microsoft.EntityFrameworkCore;
using RadioPlaysTracker.Core.Interfaces;
using RadioPlaysTracker.Infrastructure.Data;

namespace RadioPlaysTracker.Infrastructure.Repositories;

public class UsageRepository : IUsageRepository
{
    private readonly AppDbContext _context;

    public UsageRepository(AppDbContext context)
    {
        _context = context;
    }

    // One atomic upsert, so concurrent visitors never lose a count. The day is
    // taken in Israel time whatever the server's or the database's time zone is.
    public Task IncrementAsync(string eventName, string label, CancellationToken cancellationToken = default) =>
        _context.Database.ExecuteSqlInterpolatedAsync(
            $"""
            INSERT INTO usage_daily (day, event, label, count)
            VALUES ((now() AT TIME ZONE 'Asia/Jerusalem')::date, {eventName}, {label}, 1)
            ON CONFLICT (day, event, label) DO UPDATE SET count = usage_daily.count + 1
            """,
            cancellationToken);
}
