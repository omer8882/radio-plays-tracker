using RadioPlaysTracker.Core.DTOs;
using RadioPlaysTracker.Core.Models;

namespace RadioPlaysTracker.Core.Interfaces;

public interface IPlayRepository
{
    Task<PaginatedResult<PlayDto>> GetStationPlaysAsync(string stationName, int page, int pageSize);
    Task<PaginatedResult<TopSongDetailDto>> GetTopSongsAsync(int days, string? stationName, int page, int pageSize);
    Task<PaginatedResult<TopArtistDto>> GetTopArtistsAsync(int days, string? stationName, int page, int pageSize);
    /// <summary>Most played song ids with their last play, without the song details.</summary>
    Task<List<(string Id, DateTime LastPlayedAt)>> GetTopSongIdsAsync(int days, int limit);
    /// <summary>Most played artist ids, without the artist details.</summary>
    Task<List<string>> GetTopArtistIdsAsync(int days, int limit);
    Task<List<PlayDto>> GetArtistPlaysAsync(string artistName, int limit = 100);
    Task<List<PlayDto>> GetArtistPlaysByIdAsync(string artistId, int limit = 100);
    Task<List<TopHitDto>> GetTopHitsAsync(int days = 7, int topN = 5);
    Task<List<TopHitDto>> GetArtistTopHitsAsync(string artistName, int? days = null, int limit = 10);
    Task<List<TopHitDto>> GetArtistTopHitsByIdAsync(string artistId, int? days = null, int limit = 10);
    Task<Dictionary<string, int>> GetSongPlaysByStationAsync(string songId, int? days = null);
    Task<SongPlayHistoryDto> GetSongPlayHistoryAsync(string songId, int page, int pageSize);
    Task<List<StationSummaryDto>> GetStationSummariesAsync();
    Task<List<SongDetailsDto>> SearchAroundAsync(string stationName, DateTime timestamp, int rangeMinutes = 15);
    Task<Play> CreateAsync(Play play);
    Task<bool> PlayExistsAsync(string songId, int stationId, DateTime playedAt);
}
