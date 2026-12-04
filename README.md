<p align="center">
  <img src="assets/advent-calendar-social.png" alt="Festive advent calendar doors with cinema-inspired lighting" width="860">
</p>

# Jellyfin Advent Calendar Plugin

An unofficial Jellyfin Advent Calendar plugin that adds a custom `/adventcalendar` page for TV episodes or a shuffled Movie Mode calendar.

**Open a door each day and watch the matching episode directly in Jellyfin.**

## Documentation

- [User guide](docs/USER_GUIDE.md): installation, configuration, access, and troubleshooting
- [Release history](CHANGELOG.md): changes in each version
- [Security policy](SECURITY.md): supported versions and private vulnerability reporting

## Project Note

This plugin was created 100% with AI.

## Demo

<p align="center">
  <img src="assets/advent-calendar-demo.gif" alt="Animated demonstration of the Jellyfin Advent Calendar Movie Mode" width="960">
</p>

A short walkthrough of opening Movie Mode doors and updating the calendar backdrop.


## What It Does

- Adds a public page at `/adventcalendar`
- Lets admins choose a Jellyfin series and one or more season numbers
- Maps doors to episodes across one or multiple seasons
- Keeps missing episode numbers in place instead of shifting later doors
- Remembers opened doors per signed-in Jellyfin user
- Supports a global missing-episode message
- Supports optional username allowlisting
- Shows a friendly message when a visitor is not signed in
- Includes an admin reset to clear remembered opened doors for all users
- Includes Movie Mode: select a movie library, tag, studio, or Die Hard Mode, assign a saved random order, and reveal a movie behind each door
- Supports one optional custom calendar background that overrides automatic series or Movie Mode backdrops
- Creates optional private, year-specific calendar playlists for selected users, including multiple playlist-only series and daily watched-item cleanup

## Current Status

- Current release: `1.7.0.0`
- Native target: stable Jellyfin `12.0`


## Jellyfin Compatibility

Advent Calendar `1.7.0.0` targets stable Jellyfin 12 and is available through the repository manifest. Jellyfin 10.11 installations should remain on [Advent Calendar 1.6.2.12](https://github.com/Lejland/jellyfin-advent-calendar/releases/tag/v1.6.2.12).

## Playback Compatibility

Calendar doors first use direct playback. If a browser cannot decode the source, such as H.265/HEVC on some browsers, the plugin automatically switches the same overlay to Jellyfin adaptive HLS playback. Server video transcoding must be enabled for this fallback.

## Third-Party Notices

Inline HLS playback bundles [hls.js 1.7.3](https://github.com/video-dev/hls.js), licensed under Apache-2.0. See [its included license](licenses/hls.js-LICENSE).

## Quick Configuration

Follow the [user guide](docs/USER_GUIDE.md) for the complete settings reference, including Series Mode, Movie Mode, calendar playlists, custom backgrounds, unlock dates, allowed users, playback, and resets.

## Install And Updates

Install through Jellyfin instead of copying plugin files manually:

1. Open **Dashboard**, then **Plugins**, then **Repositories**.
2. Add this repository URL:

```text
https://raw.githubusercontent.com/Lejland/jellyfin-advent-calendar/main/artifacts/repository/manifest.json
```

3. Open the plugin catalog, install **Advent Calendar**, then restart Jellyfin if requested.

When a new release is published, Jellyfin will show it under plugin updates. Install the update and restart Jellyfin if requested.

## License

This project is licensed under the [MIT License](LICENSE).
