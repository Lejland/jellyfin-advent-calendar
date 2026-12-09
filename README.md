<p align="center">
  <img src="assets/advent-calendar-social.png" alt="Jellyfin Advent Calendar with festive doors and cinema-inspired lighting" width="860">
</p>

<h1 align="center">Jellyfin Advent Calendar</h1>

<p align="center">
  Turn episodes or movies from your Jellyfin library into a personal, interactive advent calendar.
</p>

<p align="center">
  <a href="https://github.com/Lejland/jellyfin-advent-calendar/releases/latest"><img src="https://img.shields.io/github/v/release/Lejland/jellyfin-advent-calendar?label=release" alt="Latest release"></a>
  <img src="https://img.shields.io/badge/tested%20on%20Jellyfin-12.4-00A4DC?logo=jellyfin&logoColor=white" alt="Tested on Jellyfin 12.4">
  <a href="https://github.com/Lejland/jellyfin-advent-calendar/stargazers"><img src="https://img.shields.io/github/stars/Lejland/jellyfin-advent-calendar?style=flat&logo=github&label=stars" alt="GitHub stars"></a>
  <a href="LICENSE"><img src="https://img.shields.io/github/license/Lejland/jellyfin-advent-calendar" alt="MIT license"></a>
</p>

Advent Calendar is an unofficial Jellyfin plugin that adds a responsive `/adventcalendar` page. Open one door each day, reveal its episode or movie, and play it without leaving the calendar. Unlocking and opened-door progress are tracked separately for every Jellyfin user.

Series Mode follows episode numbers across one or more seasons. Movie Mode builds a saved, shuffled calendar from a library, tag, studio, or combined library-and-tag filter. Optional calendar playlists make the day's content available in Jellyfin for viewing later on another device.

## Demo

<p align="center">
  <img src="assets/advent-calendar-demo.webp" alt="Animated walkthrough of opening a Movie Mode door and changing the calendar backdrop" width="960">
</p>

The calendar uses a desktop mosaic, a two-column tablet layout, and a single-column phone layout that brings the current door into view.

## Highlights

### Calendar experience

- Configurable opening date and number of doors; the traditional default is December 1 with 24 doors.
- Earlier unlocked doors remain available, so users can catch up throughout the calendar.
- Per-user opened-door progress and per-user Movie Mode backdrops.
- Responsive desktop, tablet, and phone layouts with a fixed, full-page background.
- Optional custom PNG, JPEG, or WebP background shared by Series Mode and Movie Mode.
- Admin debug mode for previewing every door outside the calendar period.

### Series Mode

- Select one Jellyfin series and one or more seasons.
- Map doors by actual episode number instead of compressing gaps.
- Keep a missing episode at its intended door without shifting later episodes.
- Show an optional global missing-content message with door-number placeholders.

### Movie Mode

- Build a calendar from a movie library, tag, studio, or library-and-tag combination.
- Shuffle once and save the movie-to-door order for every user.
- Reshuffle only when an administrator requests a new order.
- Reveal movie artwork when a door opens and use the latest opened movie backdrop for that user.
- Use a built-in mystery-cinema design before a movie has been revealed.
- Enable **Die Hard Mode** for a shuffled marathon that settles the Christmas-movie debate.

### Playback and access

- Play content in an overlay directly on the calendar page.
- Fall back to Jellyfin adaptive HLS when a browser cannot decode the original file, including H.265/HEVC on some clients.
- Optionally request fullscreen when playback starts.
- Restrict the calendar to selected Jellyfin users or allow every signed-in user.
- Keep configuration, reset, background, and content-selection operations administrator-only.

### Calendar playlists

- Create a private, year-specific Jellyfin playlist for each selected user.
- Add the active calendar item for the current day.
- Add matching daily episodes from additional playlist-only series without changing the webpage calendar.
- Keep configured order or use stable random ordering when several items share a day.
- Exclude watched items while retaining unwatched entries for catch-up.
- Sync manually or automatically every day at 00:05.

## Compatibility

| Plugin version | Jellyfin version | Status |
| --- | --- | --- |
| `1.7.x` | Jellyfin `12.x` | Native Jellyfin 12 release; tested on `12.4` |
| [`1.6.2.12`](https://github.com/Lejland/jellyfin-advent-calendar/releases/tag/v1.6.2.12) | Jellyfin `10.11` | Last compatible release |

The current release is [Advent Calendar 1.7.0.1](https://github.com/Lejland/jellyfin-advent-calendar/releases/tag/v1.7.0.1), confirmed working on Jellyfin `12.4`. Do not install the Jellyfin 12 build on Jellyfin 10.11.

> **Legacy support:** Jellyfin 10.11 is no longer actively tested as of December 1, 2026. Release `1.6.2.12` may continue to work, so you are welcome to use it. If it does not, please [open an issue](https://github.com/Lejland/jellyfin-advent-calendar/issues) with the specific error message and relevant Jellyfin log entries. Development and testing will always prioritize the newest stable Jellyfin release over legacy versions.

## Install

The recommended installation method is Jellyfin's plugin catalog. It also provides update notifications for future releases.

1. Open **Dashboard** -> **Plugins** -> **Repositories**.
2. Add this repository URL:

```text
https://raw.githubusercontent.com/Lejland/jellyfin-advent-calendar/main/artifacts/repository/manifest.json
```

3. Open **Catalog**, find **Advent Calendar**, and select **Install**.
4. Restart Jellyfin when requested.

For a manual installation, download the ZIP from the [latest release](https://github.com/Lejland/jellyfin-advent-calendar/releases/latest), extract it into the Jellyfin plugin directory, and restart Jellyfin. Keep the DLL and its `.deps.json` file together.

## Quick Start

1. Open **Dashboard** -> **Plugins** -> **Advent Calendar**.
2. Set the page title, opening date, door count, language, and allowed users.
3. For Series Mode, select a series and enter its season numbers.
4. For Movie Mode, enable it, select a source and save the configuration to create the fixed door order.
5. Optionally enable **Debug mode: unlock all doors** while testing.
6. Select **Open advent calendar page**, or visit `/adventcalendar` on your Jellyfin server.
7. Disable debug mode before using the live calendar.

See the [user guide](docs/USER_GUIDE.md) for every setting, playlist setup, custom backgrounds, Movie Mode filters, and troubleshooting.

## How Unlocking Works

Door 1 opens on the configured recurring month and day. Each following door opens one day later, including calendars that continue into the next month or year. Once a door unlocks, it stays available for the rest of that calendar window.

Opened doors are remembered independently for each signed-in user. An administrator can reset all remembered doors for the current year from the plugin configuration page.

## Playback Notes

The plugin first attempts direct browser playback. If the browser cannot decode the source, it requests a compatible Jellyfin HLS stream in the same overlay. Jellyfin video transcoding must be enabled for this fallback.

Inline HLS playback bundles [hls.js 1.7.3](https://github.com/video-dev/hls.js), licensed under Apache-2.0. See the [included third-party license](licenses/hls.js-LICENSE).

## Documentation and Support

- [User guide](docs/USER_GUIDE.md): installation, configuration, access, playlists, and troubleshooting
- [Changelog](CHANGELOG.md): release-by-release changes
- [Releases](https://github.com/Lejland/jellyfin-advent-calendar/releases): downloadable builds and release notes
- [Issues](https://github.com/Lejland/jellyfin-advent-calendar/issues): bug reports and feature requests
- [Security policy](SECURITY.md): supported versions and private vulnerability reporting

## Support the Project

If Advent Calendar is useful on your server, [star the repository](https://github.com/Lejland/jellyfin-advent-calendar). Stars help other Jellyfin administrators discover the plugin.

## Project Note

This plugin was created 100% with AI, with its behavior and releases tested by the project owner on real Jellyfin servers and clients.

Advent Calendar is a community project and is not affiliated with or endorsed by Jellyfin.

## License

Licensed under the [MIT License](LICENSE).
