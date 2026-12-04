namespace Jellyfin.Plugin.AdventCalendar.Models;

public sealed class PlaylistSeriesSourceConfiguration
{
    public string SeriesId { get; set; } = string.Empty;

    public string SeriesName { get; set; } = string.Empty;

    public string SeasonNumbers { get; set; } = "1";
}
