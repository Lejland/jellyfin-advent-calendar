using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jellyfin.Data.Enums;
using Jellyfin.Plugin.AdventCalendar.Models;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Playlists;
using MediaBrowser.Model.Entities;
using MediaBrowser.Model.Playlists;
using MediaBrowser.Model.Querying;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.AdventCalendar;

public sealed class AdventPlaylistService
{
    private readonly ILibraryManager _libraryManager;
    private readonly IUserDataManager _userDataManager;
    private readonly IUserManager _userManager;
    private readonly IPlaylistManager _playlistManager;
    private readonly ILogger<AdventPlaylistService> _logger;
    private readonly SemaphoreSlim _syncLock = new(1, 1);

    public AdventPlaylistService(
        ILibraryManager libraryManager,
        IUserDataManager userDataManager,
        IUserManager userManager,
        IPlaylistManager playlistManager,
        ILogger<AdventPlaylistService> logger)
    {
        _libraryManager = libraryManager;
        _userDataManager = userDataManager;
        _userManager = userManager;
        _playlistManager = playlistManager;
        _logger = logger;
    }

    public IReadOnlyList<object> GetUsers()
    {
        return _userManager.GetUsers()
            .OrderBy(user => user.Username)
            .Select(user => new
            {
                id = user.Id.ToString("N", CultureInfo.InvariantCulture),
                name = user.Username
            })
            .Cast<object>()
            .ToList();
    }

    public async Task<PlaylistSyncResultDto> SyncAsync(CancellationToken cancellationToken)
    {
        await _syncLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return await SyncInternalAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _syncLock.Release();
        }
    }

    public async Task<PlaylistSyncResultDto> ClearAsync(CancellationToken cancellationToken)
    {
        await _syncLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var config = Plugin.Instance.Configuration;
            var now = DateTime.Now;
            var doorCount = Math.Clamp(config.DoorCount, 1, 31);
            var unlockedDoorCount = GetUnlockedDoorCount(now, doorCount, config.FirstDoorMonth, config.FirstDoorDay);
            var calendarYear = GetCalendarYear(now, doorCount, config.FirstDoorMonth, config.FirstDoorDay);
            var state = DeserializeState(config.PlaylistStateJson);
            var removedCount = 0;
            var playlistCount = 0;
            var errors = new List<string>();

            foreach (var userId in GetSelectedUserIds(config))
            {
                cancellationToken.ThrowIfCancellationRequested();
                var user = _userManager.GetUserById(userId);
                if (user is null)
                {
                    errors.Add($"Jellyfin user {userId:N} was not found.");
                    continue;
                }

                var key = userId.ToString("N", CultureInfo.InvariantCulture);
                if (!state.Users.TryGetValue(key, out var userState)
                    || !Guid.TryParse(userState.PlaylistId, out var playlistId))
                {
                    continue;
                }

                var playlist = _playlistManager.GetPlaylistForUser(playlistId, userId);
                if (playlist is null)
                {
                    continue;
                }

                var itemIds = playlist.GetManageableItems()
                    .Select(entry => entry.Item1.ItemId)
                    .Where(itemId => itemId.HasValue)
                    .Select(itemId => itemId!.Value.ToString("N", CultureInfo.InvariantCulture))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray();

                if (itemIds.Length > 0)
                {
                    await _playlistManager.RemoveItemFromPlaylistAsync(
                        playlist.Id.ToString("N", CultureInfo.InvariantCulture),
                        itemIds).ConfigureAwait(false);
                    removedCount += itemIds.Length;
                }

                userState.CalendarYear = calendarYear;
                userState.ClearedThroughDoor = unlockedDoorCount;
                userState.AddedUtc.Clear();
                userState.CompletedItemIds = [];
                playlistCount++;
            }

            config.PlaylistStateJson = JsonSerializer.Serialize(state);
            Plugin.Instance.SaveConfiguration();

            return new PlaylistSyncResultDto
            {
                PlaylistCount = playlistCount,
                RemovedCount = removedCount,
                UnlockedDoorCount = unlockedDoorCount,
                Errors = errors.ToArray(),
                Message = playlistCount == 0
                    ? "No managed calendar playlists exist yet."
                    : $"Cleared {removedCount} item(s) from {playlistCount} calendar playlist(s). Future doors will still be added."
            };
        }
        finally
        {
            _syncLock.Release();
        }
    }

    private async Task<PlaylistSyncResultDto> SyncInternalAsync(CancellationToken cancellationToken)
    {
        var config = Plugin.Instance.Configuration;
        if (!config.PlaylistEnabled)
        {
            return new PlaylistSyncResultDto { Message = "Calendar playlist is disabled." };
        }

        var selectedUserIds = GetSelectedUserIds(config);
        if (selectedUserIds.Count == 0)
        {
            return new PlaylistSyncResultDto
            {
                Errors = ["Select at least one Jellyfin playlist user."],
                Message = "No playlist users are selected."
            };
        }

        var now = DateTime.Now;
        var doorCount = Math.Clamp(config.DoorCount, 1, 31);
        var unlockedDoorCount = GetUnlockedDoorCount(now, doorCount, config.FirstDoorMonth, config.FirstDoorDay);
        var calendarYear = GetCalendarYear(now, doorCount, config.FirstDoorMonth, config.FirstDoorDay);
        var itemsByDoor = BuildPlaylistItemsByDoor(config, doorCount, calendarYear);
        var state = DeserializeState(config.PlaylistStateJson);
        var errors = new List<string>();
        var playlistCount = 0;
        var addedCount = 0;
        var removedCount = 0;

        foreach (var userId in selectedUserIds)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var user = _userManager.GetUserById(userId);
            if (user is null)
            {
                errors.Add($"Jellyfin user {userId:N} was not found.");
                continue;
            }

            try
            {
                var key = userId.ToString("N", CultureInfo.InvariantCulture);
                if (!state.Users.TryGetValue(key, out var userState) || userState.CalendarYear != calendarYear)
                {
                    userState = new PlaylistUserState { CalendarYear = calendarYear };
                    state.Users[key] = userState;
                }

                var playlist = await GetOrCreatePlaylistAsync(config, userId, calendarYear, userState).ConfigureAwait(false);
                var existingItemIds = playlist.GetManageableItems()
                    .Select(entry => entry.Item1.ItemId)
                    .Where(itemId => itemId.HasValue)
                    .Select(itemId => itemId!.Value)
                    .ToHashSet();

                var completedIds = userState.CompletedItemIds
                    .Select(value => Guid.TryParse(value, out var id) ? id : Guid.Empty)
                    .Where(id => id != Guid.Empty)
                    .ToHashSet();

                var desiredItems = itemsByDoor
                    .Where(entry => entry.Key <= unlockedDoorCount && entry.Key > userState.ClearedThroughDoor)
                    .OrderBy(entry => entry.Key)
                    .SelectMany(entry => entry.Value)
                    .DistinctBy(item => item.Id)
                    .ToList();
                var desiredIds = desiredItems.Select(item => item.Id).ToHashSet();

                var removals = new HashSet<Guid>();
                foreach (var tracked in userState.AddedUtc.ToArray())
                {
                    if (!Guid.TryParse(tracked.Key, out var itemId))
                    {
                        userState.AddedUtc.Remove(tracked.Key);
                        continue;
                    }

                    if (!desiredIds.Contains(itemId) || completedIds.Contains(itemId))
                    {
                        if (existingItemIds.Contains(itemId))
                        {
                            removals.Add(itemId);
                        }

                        userState.AddedUtc.Remove(tracked.Key);
                        continue;
                    }

                    if (!config.PlaylistRemoveWatchedNextDay
                        || tracked.Value.ToLocalTime().Date >= now.Date)
                    {
                        continue;
                    }

                    var item = _libraryManager.GetItemById(itemId);
                    if (item is null)
                    {
                        continue;
                    }

                    var userData = _userDataManager.GetUserData(user, item);
                    if (userData is not null
                        && userData.Played
                        && userData.LastPlayedDate.HasValue
                        && userData.LastPlayedDate.Value.ToUniversalTime() >= tracked.Value.AddSeconds(-5))
                    {
                        removals.Add(itemId);
                        completedIds.Add(itemId);
                        userState.AddedUtc.Remove(tracked.Key);
                    }
                }

                if (removals.Count > 0)
                {
                    await _playlistManager.RemoveItemFromPlaylistAsync(
                        playlist.Id.ToString("N", CultureInfo.InvariantCulture),
                        removals.Select(id => id.ToString("N", CultureInfo.InvariantCulture))).ConfigureAwait(false);
                    existingItemIds.ExceptWith(removals);
                    removedCount += removals.Count;
                }

                var itemsToAdd = desiredItems
                    .Where(item => !completedIds.Contains(item.Id) && !existingItemIds.Contains(item.Id))
                    .ToList();

                if (itemsToAdd.Count > 0)
                {
                    await _playlistManager.AddItemToPlaylistAsync(
                        playlist.Id,
                        itemsToAdd.Select(item => item.Id).ToArray(),
                        null,
                        userId).ConfigureAwait(false);
                    addedCount += itemsToAdd.Count;
                }

                foreach (var item in desiredItems.Where(item => !completedIds.Contains(item.Id)))
                {
                    var itemKey = item.Id.ToString("N", CultureInfo.InvariantCulture);
                    userState.AddedUtc.TryAdd(itemKey, DateTime.UtcNow);
                }

                userState.CompletedItemIds = completedIds
                    .Select(id => id.ToString("N", CultureInfo.InvariantCulture))
                    .OrderBy(id => id, StringComparer.OrdinalIgnoreCase)
                    .ToArray();
                playlistCount++;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to synchronize the Advent Calendar playlist for user {Username}.", user.Username);
                errors.Add($"{user.Username}: {ex.Message}");
            }
        }

        config.PlaylistStateJson = JsonSerializer.Serialize(state);
        Plugin.Instance.SaveConfiguration();

        return new PlaylistSyncResultDto
        {
            PlaylistCount = playlistCount,
            AddedCount = addedCount,
            RemovedCount = removedCount,
            UnlockedDoorCount = unlockedDoorCount,
            Errors = errors.ToArray(),
            Message = unlockedDoorCount == 0
                ? "No doors are currently unlocked. The playlists are ready for the next calendar period."
                : $"Synced {playlistCount} calendar playlist(s): {addedCount} added, {removedCount} removed."
        };
    }

    private async Task<Playlist> GetOrCreatePlaylistAsync(
        PluginConfiguration config,
        Guid userId,
        int calendarYear,
        PlaylistUserState userState)
    {
        if (Guid.TryParse(userState.PlaylistId, out var storedPlaylistId))
        {
            var storedPlaylist = _playlistManager.GetPlaylistForUser(storedPlaylistId, userId);
            if (storedPlaylist is not null)
            {
                return storedPlaylist;
            }
        }

        var playlistName = BuildPlaylistName(config.PlaylistNameTemplate, calendarYear);
        var result = await _playlistManager.CreatePlaylist(new PlaylistCreationRequest
        {
            Name = playlistName,
            UserId = userId,
            MediaType = MediaType.Video,
            ItemIdList = [],
            Users = [new PlaylistUserPermissions(userId, true)],
            Public = false
        }).ConfigureAwait(false);

        if (!Guid.TryParse(result.Id, out var playlistId))
        {
            throw new InvalidOperationException("Jellyfin created the playlist but returned an invalid identifier.");
        }

        userState.PlaylistId = playlistId.ToString("N", CultureInfo.InvariantCulture);
        return _playlistManager.GetPlaylistForUser(playlistId, userId)
            ?? throw new InvalidOperationException("Jellyfin created the playlist but it could not be loaded.");
    }

    private IReadOnlyDictionary<int, IReadOnlyList<BaseItem>> BuildPlaylistItemsByDoor(
        PluginConfiguration config,
        int doorCount,
        int calendarYear)
    {
        var itemsByDoor = Enumerable.Range(1, doorCount)
            .ToDictionary(door => door, _ => new List<BaseItem>());

        if (config.PlaylistIncludeActiveCalendar)
        {
            if (config.MovieModeEnabled)
            {
                var movieIds = DeserializeStringArray(config.MovieDoorAssignmentsJson);
                for (var index = 0; index < movieIds.Count && index < doorCount; index++)
                {
                    if (TryGetItem(movieIds[index], out var movie))
                    {
                        itemsByDoor[index + 1].Add(movie);
                    }
                }
            }
            else
            {
                AddSeriesSource(
                    new PlaylistSeriesSourceConfiguration
                    {
                        SeriesId = config.SeriesId,
                        SeriesName = config.SeriesName,
                        SeasonNumbers = config.SeasonNumbers
                    },
                    doorCount,
                    itemsByDoor);
            }
        }

        foreach (var source in DeserializeSources(config.PlaylistSeriesSourcesJson))
        {
            AddSeriesSource(source, doorCount, itemsByDoor);
        }

        var useRandomOrder = string.Equals(config.PlaylistDailyOrder, "random", StringComparison.OrdinalIgnoreCase);
        return itemsByDoor.ToDictionary(
            entry => entry.Key,
            entry => (IReadOnlyList<BaseItem>)(useRandomOrder
                ? entry.Value
                    .DistinctBy(item => item.Id)
                    .OrderBy(item => GetStableRandomKey(calendarYear, entry.Key, item.Id))
                    .ToList()
                : entry.Value.DistinctBy(item => item.Id).ToList()));
    }

    private void AddSeriesSource(
        PlaylistSeriesSourceConfiguration source,
        int doorCount,
        IDictionary<int, List<BaseItem>> itemsByDoor)
    {
        if (!TryGetItem(source.SeriesId, out var series)
            || !string.Equals(series.GetType().Name, "Series", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var seasons = GetSeasons(series);
        var selectedSeasons = ParseSeasonNumbers(source.SeasonNumbers)
            .Select(number => seasons.FirstOrDefault(season => (season.IndexNumber ?? 0) == number))
            .Where(season => season is not null)
            .Cast<BaseItem>()
            .ToList();
        var mappedEpisodes = BuildExactEpisodeDoorMap(selectedSeasons, doorCount);

        foreach (var entry in mappedEpisodes)
        {
            itemsByDoor[entry.Key].Add(entry.Value);
        }
    }

    private Dictionary<int, BaseItem> BuildExactEpisodeDoorMap(
        IReadOnlyList<BaseItem> selectedSeasons,
        int doorCount)
    {
        var map = new Dictionary<int, BaseItem>();
        var doorOffset = 0;

        foreach (var season in selectedSeasons)
        {
            var episodes = GetEpisodes(season);
            foreach (var episode in episodes)
            {
                if (episode.IndexNumber is not > 0)
                {
                    continue;
                }

                var doorNumber = doorOffset + episode.IndexNumber.Value;
                if (doorNumber <= doorCount)
                {
                    map[doorNumber] = episode;
                }
            }

            var highestEpisodeNumber = episodes
                .Select(item => item.IndexNumber ?? 0)
                .DefaultIfEmpty(0)
                .Max();
            doorOffset += Math.Max(highestEpisodeNumber, episodes.Count);
            if (doorOffset >= doorCount)
            {
                break;
            }
        }

        return map;
    }

    private IReadOnlyList<BaseItem> GetSeasons(BaseItem series)
    {
        return _libraryManager.GetItemList(new InternalItemsQuery
        {
            Recursive = true,
            Parent = series,
            IncludeItemTypes = [BaseItemKind.Season]
        })
        .OrderBy(item => item.IndexNumber ?? int.MaxValue)
        .ThenBy(item => item.Name)
        .ToList();
    }

    private IReadOnlyList<BaseItem> GetEpisodes(BaseItem season)
    {
        return _libraryManager.GetItemList(new InternalItemsQuery
        {
            Recursive = true,
            Parent = season,
            IncludeItemTypes = [BaseItemKind.Episode]
        })
        .OrderBy(item => item.IndexNumber ?? int.MaxValue)
        .ThenBy(item => item.Name)
        .ToList();
    }

    private bool TryGetItem(string rawItemId, out BaseItem item)
    {
        item = null!;
        if (!Guid.TryParse(rawItemId, out var itemId))
        {
            return false;
        }

        item = _libraryManager.GetItemById(itemId)!;
        return item is not null;
    }

    private static IReadOnlyList<Guid> GetSelectedUserIds(PluginConfiguration config)
    {
        return DeserializeStringArray(config.PlaylistUserIdsJson)
            .Select(value => Guid.TryParse(value, out var userId) ? userId : Guid.Empty)
            .Where(userId => userId != Guid.Empty)
            .Distinct()
            .ToList();
    }

    private static IReadOnlyList<PlaylistSeriesSourceConfiguration> DeserializeSources(string? json)
    {
        try
        {
            return JsonSerializer.Deserialize<PlaylistSeriesSourceConfiguration[]>(json ?? string.Empty) ?? [];
        }
        catch
        {
            return [];
        }
    }

    private static IReadOnlyList<string> DeserializeStringArray(string? json)
    {
        try
        {
            return JsonSerializer.Deserialize<string[]>(json ?? string.Empty) ?? [];
        }
        catch
        {
            return [];
        }
    }

    private static IReadOnlyList<int> ParseSeasonNumbers(string? value)
    {
        var seasons = (value ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(part => int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : 0)
            .Where(number => number > 0)
            .Distinct()
            .ToList();
        return seasons.Count > 0 ? seasons : [1];
    }

    private static PlaylistStateStore DeserializeState(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new PlaylistStateStore();
        }

        try
        {
            var state = JsonSerializer.Deserialize<PlaylistStateStore>(json) ?? new PlaylistStateStore();
            state.Users ??= new Dictionary<string, PlaylistUserState>(StringComparer.OrdinalIgnoreCase);
            foreach (var userState in state.Users.Values)
            {
                userState.AddedUtc ??= new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
                userState.CompletedItemIds ??= [];
            }

            return state;
        }
        catch
        {
            return new PlaylistStateStore();
        }
    }

    private static string BuildPlaylistName(string? template, int calendarYear)
    {
        var safeTemplate = string.IsNullOrWhiteSpace(template) ? "Advent Calendar {year}" : template.Trim();
        return safeTemplate.Replace(
            "{year}",
            calendarYear.ToString(CultureInfo.InvariantCulture),
            StringComparison.OrdinalIgnoreCase);
    }

    private static string GetStableRandomKey(int year, int doorNumber, Guid itemId)
    {
        var input = Encoding.UTF8.GetBytes($"{year}:{doorNumber}:{itemId:N}");
        return Convert.ToHexString(SHA256.HashData(input));
    }

    private static int GetUnlockedDoorCount(
        DateTime now,
        int doorCount,
        int firstDoorMonth,
        int firstDoorDay)
    {
        var activeStart = GetMostRecentFirstDoorDate(now, firstDoorMonth, firstDoorDay);
        var activeEnd = activeStart.AddDays(doorCount - 1);
        if (now.Date < activeStart || now.Date > activeEnd)
        {
            return 0;
        }

        return (now.Date - activeStart).Days + 1;
    }

    private static int GetCalendarYear(
        DateTime now,
        int doorCount,
        int firstDoorMonth,
        int firstDoorDay)
    {
        var activeStart = GetMostRecentFirstDoorDate(now, firstDoorMonth, firstDoorDay);
        return now.Date <= activeStart.AddDays(doorCount - 1) ? activeStart.Year : now.Year;
    }

    private static DateTime GetMostRecentFirstDoorDate(DateTime now, int firstDoorMonth, int firstDoorDay)
    {
        var currentYearStart = CreateFirstDoorDate(now.Year, firstDoorMonth, firstDoorDay);
        return now.Date >= currentYearStart
            ? currentYearStart
            : CreateFirstDoorDate(now.Year - 1, firstDoorMonth, firstDoorDay);
    }

    private static DateTime CreateFirstDoorDate(int year, int month, int day)
    {
        var safeMonth = Math.Clamp(month, 1, 12);
        var safeDay = Math.Clamp(day, 1, DateTime.DaysInMonth(year, safeMonth));
        return new DateTime(year, safeMonth, safeDay);
    }

    private sealed class PlaylistStateStore
    {
        public Dictionary<string, PlaylistUserState> Users { get; set; } =
            new(StringComparer.OrdinalIgnoreCase);
    }

    private sealed class PlaylistUserState
    {
        public int CalendarYear { get; set; }

        public string PlaylistId { get; set; } = string.Empty;

        public int ClearedThroughDoor { get; set; }

        public Dictionary<string, DateTime> AddedUtc { get; set; } =
            new(StringComparer.OrdinalIgnoreCase);

        public string[] CompletedItemIds { get; set; } = [];
    }
}
