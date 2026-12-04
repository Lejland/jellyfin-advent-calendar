using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Jellyfin.Plugin.AdventCalendar.Models;
using System.Net.Mime;

namespace Jellyfin.Plugin.AdventCalendar.Controllers;

[ApiController]
public sealed class AdventCalendarController : ControllerBase
{
    private readonly AdventCalendarService _service;
    private readonly AdventPlaylistService _playlistService;

    public AdventCalendarController(AdventCalendarService service, AdventPlaylistService playlistService)
    {
        _service = service;
        _playlistService = playlistService;
    }

    [AllowAnonymous]
    [HttpGet("/adventcalendar")]
    [Produces("text/html")]
    public IActionResult GetCalendarPage()
    {
        return Content(RenderEmbeddedResource("Web.adventcalendar.html"), "text/html");
    }

    [AllowAnonymous]
    [HttpGet("/adventcalendar/assets/adventcalendar-icon.svg")]
    [Produces("image/svg+xml")]
    public IActionResult GetCalendarIcon()
    {
        return Content(RenderEmbeddedResource("Web.adventcalendar-icon.svg"), "image/svg+xml");
    }

    [AllowAnonymous]
    [HttpGet("/adventcalendar/assets/adventcalendar.css")]
    [Produces("text/css")]
    public IActionResult GetCalendarStyles()
    {
        return Content(RenderEmbeddedResource("Web.adventcalendar.css"), "text/css");
    }

    [AllowAnonymous]
    [HttpGet("/adventcalendar/assets/custom-background")]
    public IActionResult GetCustomBackground()
    {
        var fileName = Plugin.Instance.Configuration.CustomBackgroundFileName;
        var contentType = fileName switch
        {
            "custom-calendar-background.png" => "image/png",
            "custom-calendar-background.jpg" => "image/jpeg",
            "custom-calendar-background.webp" => "image/webp",
            _ => null
        };

        if (contentType is null)
        {
            return NotFound();
        }

        var path = Path.Combine(Plugin.Instance.DataFolderPath, fileName);
        return System.IO.File.Exists(path) ? PhysicalFile(path, contentType) : NotFound();
    }

    [Authorize(Policy = "RequiresElevation")]
    [HttpPost("/adventcalendar/admin/background")]
    public async Task<IActionResult> UploadCustomBackground(IFormFile file)
    {
        if (file.Length == 0 || file.Length > 2 * 1024 * 1024 || !new[] { "image/png", "image/jpeg", "image/webp" }.Contains(file.ContentType)) return BadRequest();
        var extension = file.ContentType == "image/png" ? ".png" : file.ContentType == "image/webp" ? ".webp" : ".jpg";
        Directory.CreateDirectory(Plugin.Instance.DataFolderPath);
        var name = "custom-calendar-background" + extension;
        await using var stream = System.IO.File.Create(Path.Combine(Plugin.Instance.DataFolderPath, name));
        await file.CopyToAsync(stream);
        Plugin.Instance.Configuration.CustomBackgroundFileName = name;
        Plugin.Instance.Configuration.CustomBackgroundImageData = string.Empty;
        Plugin.Instance.SaveConfiguration();
        return Ok(new { success = true });
    }

    [Authorize(Policy = "RequiresElevation")]
    [HttpPost("/adventcalendar/admin/background/remove")]
    public IActionResult RemoveCustomBackground()
    {
        Plugin.Instance.Configuration.CustomBackgroundFileName = string.Empty;
        Plugin.Instance.Configuration.CustomBackgroundImageData = string.Empty;
        Plugin.Instance.SaveConfiguration();
        return Ok(new { success = true });
    }

    [AllowAnonymous]
    [HttpGet("/adventcalendar/assets/movie-mystery-cinema.png")]
    public IActionResult GetMovieMysteryArtwork()
    {
        var assembly = typeof(Plugin).Assembly;
        var stream = assembly.GetManifestResourceStream("Jellyfin.Plugin.AdventCalendar.assets.movie-mystery-cinema.png")
            ?? throw new InvalidOperationException("Movie mystery artwork was not found.");
        return File(stream, "image/png");
    }

    [AllowAnonymous]
    [HttpGet("/adventcalendar/assets/hls.min.js")]
    [Produces("application/javascript")]
    public IActionResult GetHlsScript()
    {
        return Content(RenderEmbeddedResource("Web.vendor.hls.min.js"), "application/javascript");
    }

    [AllowAnonymous]
    [HttpGet("/adventcalendar/assets/adventcalendar.js")]
    [Produces("application/javascript")]
    public IActionResult GetCalendarScript()
    {
        return Content(RenderEmbeddedResource("Web.adventcalendar.js"), "application/javascript");
    }

    [AllowAnonymous]
    [HttpGet("/adventcalendar/state")]
    public ActionResult<AdventCalendarStateDto> GetState()
    {
        return Ok(_service.BuildState(IsAuthenticated(), GetCurrentUsername(), Request.PathBase.Value ?? string.Empty));
    }

    [Authorize]
    [HttpGet("/adventcalendar/door/{doorNumber:int}")]
    public ActionResult<AdventCalendarDoorDto> GetDoor(int doorNumber)
    {
        return Ok(_service.ResolveDoor(GetCurrentUsername(), Request.PathBase.Value ?? string.Empty, doorNumber));
    }

    [Authorize(Policy = "RequiresElevation")]
    [HttpPost("/adventcalendar/admin/reset")]
    [Produces(MediaTypeNames.Application.Json)]
    public IActionResult ResetOpenedDoors()
    {
        _service.ResetOpenedDoors();
        return Ok(new { success = true });
    }

    [Authorize(Policy = "RequiresElevation")]
    [HttpPost("/adventcalendar/admin/movies/reshuffle")]
    public IActionResult ReshuffleMovies()
    {
        return Ok(new { count = _service.ReshuffleMovies() });
    }

    [Authorize(Policy = "RequiresElevation")]
    [HttpGet("/adventcalendar/admin/movies/diehard-count")]
    public IActionResult GetDieHardMovieCount()
    {
        return Ok(new { count = _service.GetDieHardMovieCount() });
    }

    [Authorize(Policy = "RequiresElevation")]
    [HttpGet("/adventcalendar/admin/movies/libraries")]
    public IActionResult GetMovieLibraries()
    {
        return Ok(_service.GetMovieLibraries());
    }

    [Authorize(Policy = "RequiresElevation")]
    [HttpGet("/adventcalendar/admin/movies/tags")]
    public IActionResult GetMovieTags()
    {
        return Ok(_service.GetMovieTags());
    }

    [Authorize(Policy = "RequiresElevation")]
    [HttpGet("/adventcalendar/admin/movies/studios")]
    public IActionResult GetMovieStudios()
    {
        return Ok(_service.GetMovieStudios());
    }

    [Authorize(Policy = "RequiresElevation")]
    [HttpGet("/adventcalendar/admin/series")]
    [Produces(MediaTypeNames.Application.Json)]
    public IActionResult SearchSeries([FromQuery] string? query)
    {
        return Ok(_service.FindSeries(query));
    }

    [Authorize(Policy = "RequiresElevation")]
    [HttpGet("/adventcalendar/admin/series/{seriesId}")]
    [Produces(MediaTypeNames.Application.Json)]
    public IActionResult GetSeries(string seriesId)
    {
        var series = _service.GetSeriesDetails(seriesId);
        return series is null ? NotFound() : Ok(series);
    }

    [Authorize(Policy = "RequiresElevation")]
    [HttpGet("/adventcalendar/admin/series/{seriesId}/seasons")]
    [Produces(MediaTypeNames.Application.Json)]
    public IActionResult GetSeriesSeasons(string seriesId)
    {
        return Ok(_service.GetSeriesSeasons(seriesId));
    }

    [Authorize(Policy = "RequiresElevation")]
    [HttpGet("/adventcalendar/admin/playlist/users")]
    public IActionResult GetPlaylistUsers()
    {
        return Ok(_playlistService.GetUsers());
    }

    [Authorize(Policy = "RequiresElevation")]
    [HttpPost("/adventcalendar/admin/playlist/sync")]
    public async Task<IActionResult> SyncPlaylist()
    {
        return Ok(await _playlistService.SyncAsync(HttpContext.RequestAborted).ConfigureAwait(false));
    }

    [Authorize(Policy = "RequiresElevation")]
    [HttpPost("/adventcalendar/admin/playlist/clear")]
    public async Task<IActionResult> ClearPlaylist()
    {
        return Ok(await _playlistService.ClearAsync(HttpContext.RequestAborted).ConfigureAwait(false));
    }

    private bool IsAuthenticated()
    {
        return User.Identity?.IsAuthenticated == true;
    }

    private string? GetCurrentUsername()
    {
        return User.Identity?.Name
            ?? User.FindFirstValue(ClaimTypes.Name)
            ?? User.FindFirstValue("name");
    }

    private string RenderEmbeddedResource(string resourceName)
    {
        var assembly = typeof(Plugin).Assembly;
        var fullResourceName = $"{typeof(Plugin).Namespace}.{resourceName}";
        using var stream = assembly.GetManifestResourceStream(fullResourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{fullResourceName}' was not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd()
            .Replace("__ADVENT_BASE_PATH__", $"{Request.PathBase}/adventcalendar", StringComparison.Ordinal)
            .Replace("__PATH_BASE__", Request.PathBase.Value ?? string.Empty, StringComparison.Ordinal)
            .Replace("__PLUGIN_ID__", Plugin.Instance.Id.ToString(), StringComparison.Ordinal);
    }
}
