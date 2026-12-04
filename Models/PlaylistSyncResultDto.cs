namespace Jellyfin.Plugin.AdventCalendar.Models;

public sealed class PlaylistSyncResultDto
{
    public int PlaylistCount { get; set; }

    public int AddedCount { get; set; }

    public int RemovedCount { get; set; }

    public int UnlockedDoorCount { get; set; }

    public string[] Errors { get; set; } = Array.Empty<string>();

    public string Message { get; set; } = string.Empty;
}
