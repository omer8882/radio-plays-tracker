using Microsoft.EntityFrameworkCore;
using RadioPlaysTracker.Core.DTOs;
using RadioPlaysTracker.Core.Interfaces;
using RadioPlaysTracker.Core.Models;
using RadioPlaysTracker.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace RadioPlaysTracker.Infrastructure.Repositories;

public class PlayRepository : IPlayRepository
{
    private readonly AppDbContext _context;
    private const string TimeFormat = "HH:mm";
    private const string FullDateTimeFormat = "dd/MM/yyyy\nHH:mm";

    // Israel timezone - handles both Windows and Linux server deployments
    private static readonly TimeZoneInfo IsraelTimeZone = GetIsraelTimeZone();
    
    // Always get current time in Israel timezone, regardless of server location
    private DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, IsraelTimeZone);

    public PlayRepository(AppDbContext context)
    {
        _context = context;
    }

    private static TimeZoneInfo GetIsraelTimeZone()
    {
        try
        {
            // Windows uses "Israel Standard Time", Linux uses "Asia/Jerusalem"
            return RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
                ? TimeZoneInfo.FindSystemTimeZoneById("Israel Standard Time")
                : TimeZoneInfo.FindSystemTimeZoneById("Asia/Jerusalem");
        }
        catch (TimeZoneNotFoundException)
        {
            // Fallback: try the other ID
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(
                    RuntimeInformation.IsOSPlatform(OSPlatform.Windows) 
                        ? "Asia/Jerusalem" 
                        : "Israel Standard Time");
            }
            catch
            {
                throw new InvalidOperationException(
                    "Could not find Israel timezone. Please ensure timezone data is installed on the server.");
            }
        }
    }

    public async Task<PaginatedResult<PlayDto>> GetStationPlaysAsync(string stationName, int page, int pageSize)
    {
        var skip = page * pageSize;
        var normalizedStation = stationName.ToLowerInvariant();

        var plays = await _context.Plays
            .AsNoTracking()
            .Include(p => p.Song)
                .ThenInclude(s => s.SongArtists)
                .ThenInclude(sa => sa.Artist)
            .Include(p => p.Song.Album)
            .Include(p => p.Station)
            .Where(p => p.Station.Name.ToLower() == normalizedStation)
            .OrderByDescending(p => p.PlayedAt)
            .Skip(skip)
            .Take(pageSize + 1)
            .ToListAsync();

        var hasMore = plays.Count > pageSize;
        if (hasMore)
        {
            plays.RemoveAt(plays.Count - 1);
        }

        var items = plays.Select(p => ToPlayDto(p, TimeFormat)).ToList();

        return new PaginatedResult<PlayDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            HasMore = hasMore
        };
    }

    public async Task<PaginatedResult<TopSongDetailDto>> GetTopSongsAsync(int days, string? stationName, int page, int pageSize)
    {
        var now = Now;
        var startDate = now.AddDays(-days);
        var normalizedStation = stationName?.ToLowerInvariant();
        var skip = page * pageSize;

        var baseQuery = _context.Plays
            .AsNoTracking()
            .Where(p => p.PlayedAt >= startDate && p.PlayedAt <= now);

        if (!string.IsNullOrWhiteSpace(normalizedStation))
        {
            baseQuery = baseQuery.Where(p => p.Station.Name.ToLower() == normalizedStation);
        }

        var aggregates = await baseQuery
            .GroupBy(p => p.SongId)
            .Select(g => new
            {
                SongId = g.Key,
                Plays = g.Count(),
                LastPlayed = g.Max(p => p.PlayedAt)
            })
            .OrderByDescending(g => g.Plays)
            .ThenByDescending(g => g.LastPlayed)
            .Skip(skip)
            .Take(pageSize + 1)
            .ToListAsync();

        var hasMore = aggregates.Count > pageSize;
        if (hasMore)
        {
            aggregates.RemoveAt(aggregates.Count - 1);
        }

        if (aggregates.Count == 0)
        {
            return new PaginatedResult<TopSongDetailDto>
            {
                Items = [],
                Page = page,
                PageSize = pageSize,
                HasMore = false
            };
        }

        var songIds = aggregates.Select(a => a.SongId).ToList();

        var songs = await _context.Songs
            .AsNoTracking()
            .Include(s => s.SongArtists.OrderBy(sa => sa.ArtistOrder))
                .ThenInclude(sa => sa.Artist)
            .Include(s => s.Album)
            .Where(s => songIds.Contains(s.Id))
            .ToListAsync();

        var stationCounts = await baseQuery
            .Where(p => songIds.Contains(p.SongId))
            .GroupBy(p => new { p.SongId, StationName = p.Station.Name })
            .Select(g => new
            {
                g.Key.SongId,
                g.Key.StationName,
                Count = g.Count()
            })
            .ToListAsync();

        var stationBreakdownLookup = stationCounts
            .GroupBy(sc => sc.SongId)
            .ToDictionary(g => g.Key, g => g.ToDictionary(x => x.StationName, x => x.Count));

        var songLookup = songs.ToDictionary(s => s.Id);

        var items = new List<TopSongDetailDto>(aggregates.Count);

        foreach (var aggregate in aggregates)
        {
            if (!songLookup.TryGetValue(aggregate.SongId, out var song))
            {
                continue;
            }

            var artistNames = string.Join(", ", song.SongArtists
                .OrderBy(sa => sa.ArtistOrder)
                .Select(sa => sa.Artist.Name));

            var breakdown = stationBreakdownLookup.TryGetValue(song.Id, out var value)
                ? new Dictionary<string, int>(value)
                : new Dictionary<string, int>();

            items.Add(new TopSongDetailDto
            {
                Id = song.Id,
                Title = song.Name,
                Artist = artistNames,
                Album = song.Album?.Name,
                ImageUrl = song.ImageUrl,
                Plays = aggregate.Plays,
                LastPlayedAt = aggregate.LastPlayed,
                StationBreakdown = breakdown
            });
        }

        return new PaginatedResult<TopSongDetailDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            HasMore = hasMore
        };
    }

    public async Task<List<(string Id, DateTime LastPlayedAt)>> GetTopSongIdsAsync(int days, int limit)
    {
        var now = Now;
        var startDate = now.AddDays(-days);

        var rows = await _context.Plays
            .AsNoTracking()
            .Where(p => p.PlayedAt >= startDate && p.PlayedAt <= now)
            .GroupBy(p => p.SongId)
            .Select(g => new { Id = g.Key, Plays = g.Count(), LastPlayed = g.Max(p => p.PlayedAt) })
            .OrderByDescending(g => g.Plays)
            .ThenByDescending(g => g.LastPlayed)
            .Take(limit)
            .ToListAsync();

        return rows.Select(r => (r.Id, r.LastPlayed)).ToList();
    }

    public async Task<List<string>> GetTopArtistIdsAsync(int days, int limit)
    {
        var now = Now;
        var startDate = now.AddDays(-days);

        return await _context.Plays
            .AsNoTracking()
            .Where(p => p.PlayedAt >= startDate && p.PlayedAt <= now)
            .SelectMany(p => p.Song.SongArtists.Select(sa => new { sa.ArtistId, p.PlayedAt }))
            .GroupBy(x => x.ArtistId)
            .Select(g => new { Id = g.Key, Plays = g.Count(), LastPlayed = g.Max(x => x.PlayedAt) })
            .OrderByDescending(g => g.Plays)
            .ThenByDescending(g => g.LastPlayed)
            .Take(limit)
            .Select(g => g.Id)
            .ToListAsync();
    }

    public async Task<PaginatedResult<TopArtistDto>> GetTopArtistsAsync(int days, string? stationName, int page, int pageSize)
    {
        var now = Now;
        var startDate = now.AddDays(-days);
        var normalizedStation = stationName?.ToLowerInvariant();
        var skip = page * pageSize;

        var baseQuery = _context.Plays
            .AsNoTracking()
            .Where(p => p.PlayedAt >= startDate && p.PlayedAt <= now);

        if (!string.IsNullOrWhiteSpace(normalizedStation))
        {
            baseQuery = baseQuery.Where(p => p.Station.Name.ToLower() == normalizedStation);
        }

        var artistAggregates = await baseQuery
            .SelectMany(p => p.Song.SongArtists.Select(sa => new
            {
                sa.ArtistId,
                sa.Artist.Name,
                p.SongId,
                p.PlayedAt
            }))
            .GroupBy(x => new { x.ArtistId, x.Name })
            .Select(g => new
            {
                g.Key.ArtistId,
                g.Key.Name,
                Plays = g.Count(),
                UniqueSongs = g.Select(x => x.SongId).Distinct().Count(),
                LastPlayed = g.Max(x => x.PlayedAt)
            })
            .OrderByDescending(g => g.Plays)
            .ThenByDescending(g => g.LastPlayed)
            .Skip(skip)
            .Take(pageSize + 1)
            .ToListAsync();

        var hasMore = artistAggregates.Count > pageSize;
        if (hasMore)
        {
            artistAggregates.RemoveAt(artistAggregates.Count - 1);
        }

        if (artistAggregates.Count == 0)
        {
            return new PaginatedResult<TopArtistDto>
            {
                Items = [],
                Page = page,
                PageSize = pageSize,
                HasMore = false
            };
        }

        var artistIds = artistAggregates.Select(a => a.ArtistId).ToList();

        // Fetch artist details including ImageUrl
        var artists = await _context.Artists
            .AsNoTracking()
            .Where(a => artistIds.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id);

        var stationCounts = await baseQuery
            .SelectMany(p => p.Song.SongArtists.Select(sa => new
            {
                sa.ArtistId,
                StationName = p.Station.Name
            }))
            .Where(x => artistIds.Contains(x.ArtistId))
            .GroupBy(x => new { x.ArtistId, x.StationName })
            .Select(g => new
            {
                g.Key.ArtistId,
                g.Key.StationName,
                Count = g.Count()
            })
            .ToListAsync();

        var stationLookup = stationCounts
            .GroupBy(sc => sc.ArtistId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var items = artistAggregates.Select(aggregate =>
        {
            stationLookup.TryGetValue(aggregate.ArtistId, out var artistStations);
            var topStation = artistStations?
                .OrderByDescending(s => s.Count)
                .ThenBy(s => s.StationName)
                .FirstOrDefault();

            return new TopArtistDto
            {
                Id = aggregate.ArtistId,
                Name = aggregate.Name,
                Plays = aggregate.Plays,
                UniqueSongs = aggregate.UniqueSongs,
                ImageUrl = artists.TryGetValue(aggregate.ArtistId, out var artist) ? artist.ImageUrl : null,
                TopStation = topStation?.StationName,
                TopStationPlays = topStation?.Count
            };
        }).ToList();

        return new PaginatedResult<TopArtistDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            HasMore = hasMore
        };
    }

    /// <summary>
    /// Resolves by artist name. Artist names are NOT unique - the catalogue holds
    /// hundreds of duplicate names, and the same performer can appear under both a
    /// Hebrew and a transliterated entry. Prefer <see cref="GetArtistPlaysByIdAsync"/>.
    /// </summary>
    public async Task<List<PlayDto>> GetArtistPlaysAsync(string artistName, int limit = 100)
    {
        var normalizedArtist = artistName.ToLowerInvariant();
        var songIds = await _context.SongArtists
            .Where(sa => sa.Artist.Name.ToLower() == normalizedArtist)
            .Select(sa => sa.SongId)
            .Distinct()
            .ToListAsync();

        return await GetPlaysForSongsAsync(songIds, limit);
    }

    public async Task<List<PlayDto>> GetArtistPlaysByIdAsync(string artistId, int limit = 100)
    {
        var songIds = await _context.SongArtists
            .Where(sa => sa.ArtistId == artistId)
            .Select(sa => sa.SongId)
            .Distinct()
            .ToListAsync();

        return await GetPlaysForSongsAsync(songIds, limit);
    }

    private async Task<List<PlayDto>> GetPlaysForSongsAsync(List<string> songIds, int limit)
    {
        if (songIds.Count == 0)
            return new List<PlayDto>();

        var plays = await _context.Plays
            .AsNoTracking()
            .Include(p => p.Song)
                .ThenInclude(s => s.SongArtists)
                .ThenInclude(sa => sa.Artist)
            .Include(p => p.Song.Album)
            .Include(p => p.Station)
            .Where(p => songIds.Contains(p.SongId))
            .OrderByDescending(p => p.PlayedAt)
            .Take(limit)
            .ToListAsync();

        return plays.Select(p => ToPlayDto(p, FullDateTimeFormat)).ToList();
    }

    public async Task<List<TopHitDto>> GetTopHitsAsync(int days = 7, int topN = 5)
    {
        var endDate = Now;
        var startDate = endDate.AddDays(-days);

        var periodQuery = _context.Plays
            .AsNoTracking()
            .Where(p => p.PlayedAt >= startDate && p.PlayedAt <= endDate);

        // Get top song IDs by play count
        var topSongs = await periodQuery
            .GroupBy(p => p.SongId)
            .Select(g => new { SongId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(topN)
            .ToListAsync();

        if (topSongs.Count == 0)
            return [];

        // Get song details
        var songIds = topSongs.Select(x => x.SongId).ToList();
        var songs = await _context.Songs
            .AsNoTracking()
            .Include(s => s.SongArtists.OrderBy(sa => sa.ArtistOrder))
                .ThenInclude(sa => sa.Artist)
            .Where(s => songIds.Contains(s.Id))
            .ToListAsync();

        // Station breakdown for every top song in a single grouped query, so the
        // caller does not have to issue one follow-up request per song.
        var stationCounts = await periodQuery
            .Where(p => songIds.Contains(p.SongId))
            .GroupBy(p => new { p.SongId, StationName = p.Station.Name })
            .Select(g => new
            {
                g.Key.SongId,
                g.Key.StationName,
                Count = g.Count()
            })
            .ToListAsync();

        var stationBreakdownLookup = stationCounts
            .GroupBy(sc => sc.SongId)
            .ToDictionary(g => g.Key, g => g.ToDictionary(x => x.StationName, x => x.Count));

        // Combine and return
        return topSongs.Select(ts =>
        {
            var song = songs.First(s => s.Id == ts.SongId);
            return new TopHitDto
            {
                Id = song.Id,
                Title = song.Name,
                Artist = string.Join(", ", song.SongArtists.Select(sa => sa.Artist.Name)),
                Hits = ts.Count,
                ImageUrl = song.ImageUrl,
                StationBreakdown = stationBreakdownLookup.TryGetValue(song.Id, out var breakdown)
                    ? breakdown
                    : new Dictionary<string, int>()
            };
        }).ToList();
    }

    /// <summary>
    /// Resolves by artist name, which is not unique. Prefer
    /// <see cref="GetArtistTopHitsByIdAsync"/>.
    /// </summary>
    public async Task<List<TopHitDto>> GetArtistTopHitsAsync(string artistName, int? days = null, int limit = 10)
    {
        var normalizedArtist = artistName.ToLowerInvariant();
        var songIds = await _context.SongArtists
            .Where(sa => sa.Artist.Name.ToLower() == normalizedArtist)
            .Select(sa => sa.SongId)
            .Distinct()
            .ToListAsync();

        return await GetTopHitsForSongsAsync(songIds, days, limit);
    }

    public async Task<List<TopHitDto>> GetArtistTopHitsByIdAsync(string artistId, int? days = null, int limit = 10)
    {
        var songIds = await _context.SongArtists
            .Where(sa => sa.ArtistId == artistId)
            .Select(sa => sa.SongId)
            .Distinct()
            .ToListAsync();

        return await GetTopHitsForSongsAsync(songIds, days, limit);
    }

    private async Task<List<TopHitDto>> GetTopHitsForSongsAsync(List<string> songIds, int? days, int limit)
    {
        if (songIds.Count == 0)
            return [];

        // Build the plays query
        var query = _context.Plays.Where(p => songIds.Contains(p.SongId));

        // Apply date filter if specified
        if (days.HasValue)
        {
            var startDate = Now.AddDays(-days.Value);
            query = query.Where(p => p.PlayedAt >= startDate);
        }

        // Get top songs by play count
        var topSongs = await query
            .GroupBy(p => p.SongId)
            .Select(g => new { SongId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(limit)
            .ToListAsync();

        if (topSongs.Count == 0)
            return [];

        // Get song details
        var topSongIds = topSongs.Select(x => x.SongId).ToList();
        var songs = await _context.Songs
            .Include(s => s.SongArtists.OrderBy(sa => sa.ArtistOrder))
                .ThenInclude(sa => sa.Artist)
            .Where(s => topSongIds.Contains(s.Id))
            .ToListAsync();

        // Combine and return, maintaining the order from topSongs
        return topSongs.Select(ts =>
        {
            var song = songs.First(s => s.Id == ts.SongId);
            return new TopHitDto
            {
                Id = song.Id,
                Title = song.Name,
                Artist = string.Join(", ", song.SongArtists.Select(sa => sa.Artist.Name)),
                Hits = ts.Count,
                ImageUrl = song.ImageUrl
            };
        }).ToList();
    }

    public async Task<Dictionary<string, int>> GetSongPlaysByStationAsync(string songId, int? days = null)
    {
        var query = _context.Plays
            .Include(p => p.Station)
            .Where(p => p.SongId == songId);

        if (days.HasValue)
        {
            var startDate = Now.AddDays(-days.Value);
            query = query.Where(p => p.PlayedAt >= startDate);
        }

        var plays = await query.ToListAsync();

        return plays
            .GroupBy(p => p.Station.Name)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    public async Task<SongPlayHistoryDto> GetSongPlayHistoryAsync(string songId, int page, int pageSize)
    {
        var skip = page * pageSize;

        var songPlays = _context.Plays
            .AsNoTracking()
            .Where(p => p.SongId == songId);

        // One aggregate pass for the lifetime figures, so the page can show totals
        // without loading every play.
        var summary = await songPlays
            .GroupBy(p => 1)
            .Select(g => new
            {
                Total = g.Count(),
                First = g.Min(p => p.PlayedAt),
                Last = g.Max(p => p.PlayedAt)
            })
            .FirstOrDefaultAsync();

        if (summary == null)
        {
            return new SongPlayHistoryDto
            {
                Items = [],
                Page = page,
                PageSize = pageSize,
                HasMore = false,
                TotalPlays = 0
            };
        }

        var plays = await songPlays
            .Include(p => p.Song)
                .ThenInclude(s => s.SongArtists)
                .ThenInclude(sa => sa.Artist)
            .Include(p => p.Song.Album)
            .Include(p => p.Station)
            .OrderByDescending(p => p.PlayedAt)
            .Skip(skip)
            .Take(pageSize + 1)
            .ToListAsync();

        var hasMore = plays.Count > pageSize;
        if (hasMore)
        {
            plays.RemoveAt(plays.Count - 1);
        }

        return new SongPlayHistoryDto
        {
            Items = plays.Select(p => ToPlayDto(p, FullDateTimeFormat)).ToList(),
            Page = page,
            PageSize = pageSize,
            HasMore = hasMore,
            TotalPlays = summary.Total,
            FirstPlayedAt = summary.First,
            LastPlayedAt = summary.Last
        };
    }

    public async Task<List<StationSummaryDto>> GetStationSummariesAsync()
    {
        // One grouped pass over plays, joined back to the station rows so a
        // station with no plays yet still appears.
        var aggregates = await _context.Plays
            .AsNoTracking()
            .GroupBy(p => p.StationId)
            .Select(g => new
            {
                StationId = g.Key,
                TotalPlays = g.Count(),
                UniqueSongs = g.Select(p => p.SongId).Distinct().Count(),
                First = g.Min(p => p.PlayedAt),
                Last = g.Max(p => p.PlayedAt)
            })
            .ToListAsync();

        var stations = await _context.Stations.AsNoTracking().ToListAsync();
        var lookup = aggregates.ToDictionary(a => a.StationId);

        return stations
            .Select(station =>
            {
                lookup.TryGetValue(station.Id, out var agg);
                return new StationSummaryDto
                {
                    Name = station.Name,
                    DisplayName = station.DisplayName,
                    TotalPlays = agg?.TotalPlays ?? 0,
                    UniqueSongs = agg?.UniqueSongs ?? 0,
                    FirstPlayedAt = agg?.First,
                    LastPlayedAt = agg?.Last
                };
            })
            .OrderByDescending(s => s.TotalPlays)
            .ToList();
    }

    public async Task<List<SongDetailsDto>> SearchAroundAsync(string stationName, DateTime timestamp, int rangeMinutes = 15)
    {
        var startTime = timestamp.AddMinutes(-rangeMinutes);
        var endTime = timestamp.AddMinutes(rangeMinutes);

        // First, get the station ID from the station name
        var station = await _context.Stations
            .FirstOrDefaultAsync(s => s.Name == stationName);

        if (station == null)
            return new List<SongDetailsDto>();

        var plays = await _context.Plays
            .Include(p => p.Song)
                .ThenInclude(s => s.SongArtists.OrderBy(sa => sa.ArtistOrder))
                .ThenInclude(sa => sa.Artist)
            .Include(p => p.Song.Album)
                .ThenInclude(a => a!.AlbumArtists.OrderBy(aa => aa.ArtistOrder))
                .ThenInclude(aa => aa.Artist)
            .Where(p => p.StationId == station.Id && p.PlayedAt >= startTime && p.PlayedAt <= endTime)
            .OrderBy(p => p.PlayedAt)
            .Take(100)
            .ToListAsync();

        return plays.Select(p => ToSongDetailsDto(p.Song, p.PlayedAt)).ToList();
    }

    public async Task<Play> CreateAsync(Play play)
    {
        _context.Plays.Add(play);
        await _context.SaveChangesAsync();
        return play;
    }

    public async Task<bool> PlayExistsAsync(string songId, int stationId, DateTime playedAt)
    {
        return await _context.Plays
            .AnyAsync(p => p.SongId == songId && p.StationId == stationId && p.PlayedAt == playedAt);
    }

    // Helper methods
    private static PlayDto ToPlayDto(Play play, string timeFormat)
    {
        var artistNames = string.Join(", ", play.Song.SongArtists
            .OrderBy(sa => sa.ArtistOrder)
            .Select(sa => sa.Artist.Name));

        return new PlayDto
        {
            Id = play.Song.Id,
            Title = play.Song.Name,
            Artist = artistNames,
            Time = play.PlayedAt.ToString(timeFormat),
            PlayedAt = play.PlayedAt,
            Station = play.Station.Name,
            Album = play.Song.Album?.Name,
            ImageUrl = play.Song.ImageUrl
        };
    }

    private static SongDetailsDto ToSongDetailsDto(Song song, DateTime? playedAt = null)
    {
        var dto = new SongDetailsDto
        {
            Id = song.Id,
            Name = song.Name,
            PlayedAt = playedAt,
            DurationMs = song.DurationMs,
            Popularity = song.Popularity,
            ImageUrl = song.ImageUrl,
            Artists = song.SongArtists
                .OrderBy(sa => sa.ArtistOrder)
                .Select(sa => new ArtistInfoDto
                {
                    Id = sa.Artist.Id,
                    Name = sa.Artist.Name,
                    ImageUrl = sa.Artist.ImageUrl
                })
                .ToList(),
            Album = song.Album != null ? new AlbumInfoDto
            {
                Id = song.Album.Id,
                Name = song.Album.Name,
                ReleaseDate = song.Album.ReleaseDate?.ToString("yyyy-MM-dd") ?? "",
                ImageUrl = song.Album.ImageUrl,
                Artists = song.Album.AlbumArtists
                    .OrderBy(aa => aa.ArtistOrder)
                    .Select(aa => new ArtistInfoDto
                    {
                        Id = aa.Artist.Id,
                        Name = aa.Artist.Name,
                        ImageUrl = aa.Artist.ImageUrl
                    })
                    .ToList()
            } : new AlbumInfoDto()
        };

        if (song.ExternalLinks != null)
        {
            dto.ExternalLinks = JsonSerializer.Deserialize<Dictionary<string, string>>(song.ExternalLinks);
        }

        return dto;
    }
}
