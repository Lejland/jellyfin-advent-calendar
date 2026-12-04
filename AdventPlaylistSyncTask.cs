using MediaBrowser.Model.Tasks;

namespace Jellyfin.Plugin.AdventCalendar;

public sealed class AdventPlaylistSyncTask : IScheduledTask
{
    private readonly AdventPlaylistService _playlistService;

    public AdventPlaylistSyncTask(AdventPlaylistService playlistService)
    {
        _playlistService = playlistService;
    }

    public string Name => "Sync Advent Calendar playlists";

    public string Key => "AdventCalendarPlaylistSync";

    public string Description => "Adds newly unlocked Advent Calendar content and removes watched entries when configured.";

    public string Category => "Advent Calendar";

    public async Task ExecuteAsync(IProgress<double> progress, CancellationToken cancellationToken)
    {
        progress.Report(0);
        await _playlistService.SyncAsync(cancellationToken).ConfigureAwait(false);
        progress.Report(100);
    }

    public IEnumerable<TaskTriggerInfo> GetDefaultTriggers()
    {
        return
        [
            new TaskTriggerInfo
            {
                Type = TaskTriggerInfoType.DailyTrigger,
                TimeOfDayTicks = TimeSpan.FromMinutes(5).Ticks
            }
        ];
    }
}
