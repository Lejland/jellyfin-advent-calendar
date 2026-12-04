# Advent Calendar User Guide

Advent Calendar turns episodes from a Jellyfin TV series into calendar doors on the public `/adventcalendar` page. Signed-in users can open eligible doors and watch the matching episode.

## Install

### Plugin catalog

1. Open **Dashboard** -> **Plugins** -> **Repositories**.
2. Add this repository URL:

```text
https://raw.githubusercontent.com/Lejland/jellyfin-advent-calendar/main/artifacts/repository/manifest.json
```

3. Open the plugin catalog, find **Advent Calendar**, and select **Install**.
4. Restart Jellyfin if requested.

New releases appear in Jellyfin after the repository refreshes.

Release `1.7.0.0` and newer target Jellyfin 12. Jellyfin 10.11 installations should use release `1.6.2.12`.

### Manual install

Download the ZIP from the [latest release](https://github.com/Lejland/jellyfin-advent-calendar/releases), extract it into your Jellyfin plugin folder, and restart Jellyfin. Keep these files together:

```text
Jellyfin.Plugin.AdventCalendar.dll
Jellyfin.Plugin.AdventCalendar.deps.json
```

## Configure

Open **Dashboard** -> **Plugins** -> **Advent Calendar**. Save after changing settings.

| Setting | Purpose |
| --- | --- |
| Page title | Heading shown on the calendar page. |
| Language | Calendar language code, such as `da-DK`. |
| Series | Jellyfin TV series used as the episode source. |
| Season numbers | Comma-separated sequence, for example `1,2`. Leave blank for season 1. |
| Door 1 opens every year on | Month and day for the first door. Defaults to December 1; earlier doors remain available until the calendar window ends. |
| Doors | Number of doors to display. |
| Custom missing episode message | Message shown when no matching episode exists. Supports `{door}` and `{doorNumber}`. |
| Allowed users | Select the Jellyfin users permitted to open the calendar page. Leave every user unselected to allow all signed-in users. |
| Try to launch playback in fullscreen | Requests fullscreen when an episode begins. |
| Debug mode: unlock all doors | Opens every door for testing. Disable it for normal use. |
| Enable Movie Mode | Uses movies instead of series episodes. When enabled, series and season fields are optional. |
| Enable Die Hard Mode | Searches all Jellyfin movies for titles containing `Die Hard`, ignoring the normal Movie source selection. Matching films are shuffled and repeated across the configured doors. |
| Movie source | Select a Jellyfin movie library, tag, studio, or a movie library and tag together. |
| Reshuffle movies | Saves a new random movie order. The order stays fixed until this button is used again or the Movie Mode source changes. |
| Custom calendar background | Optional PNG, JPEG, or WebP image up to 2 MB. It overrides automatic backdrops in both modes until removed. |
| Enable calendar playlist | Creates and maintains a private, year-specific playlist for each selected playlist user. |

The green **Open advent calendar page** button opens the public page. The red **Close all opened doors** button resets opened-door state for every user for the current year.

## Movie Mode

Enable **Movie Mode**, choose a movie library, tag, studio, or movie library and tag, and save the configuration. The plugin resolves the matching movies, shuffles them once, and saves that order for every user. Unopened doors use the mystery-movie artwork. When a user opens a door, they see that movie’s primary image and, without a custom calendar background, their page switches to the most recently opened movie’s backdrop.

Use **Reshuffle movies** only when you intentionally want a new movie order. If fewer movies exist than doors, remaining doors show the configured missing-content message.

### Die Hard Mode

Enable **Die Hard Mode** while Movie Mode is enabled to create a Die Hard marathon calendar. The plugin searches all Jellyfin movies for titles containing `Die Hard`, ignoring the normal Movie source selection. It shuffles matching films and repeats that shuffled set until every configured door has a movie. If none are found, administrators see an alert and users who try to open a door see `No Die Hard movies found. Christmas is cancelled.`

## Calendar Playlists

Enable **Calendar playlist** and select one or more playlist users. Each selected user receives a private playlist whose name can include `{year}`. Playlist access is separate from the calendar page's **Allowed users** setting.

The playlist can include the active webpage calendar and any number of additional playlist-only series. For each calendar day, every configured series contributes the episode matching that door number. Movie Mode contributes the movie assigned to that day's door. Multiple daily items can keep their configured order or use a stable random order.

Use **Sync playlist now** to apply changes immediately. The scheduled task also syncs enabled playlists daily at 00:05. When **Exclude watched items** is enabled, every sync removes watched items and avoids adding content already marked watched; unwatched items remain for catch-up. Resetting an item's watched status allows a later sync to add it again. **Clear managed playlists** removes playlists created by the plugin.

## Custom Background

Upload one PNG, JPEG, or WebP image up to 2 MB from the plugin configuration page. The image is stored in the Jellyfin plugin data folder and is used as the page background in both Series Mode and Movie Mode. Select **Remove background image** to restore automatic series or Movie Mode backdrops.

## How Doors Work

- Door mapping follows actual episode numbers. A missing episode 9 leaves door 9 missing instead of shifting later episodes.
- With multiple seasons, the next season starts after the highest door used by the preceding season.
- Opened doors are stored separately for each signed-in Jellyfin user.
- Signed-out visitors see a friendly message. Opening a door requires signing in.
- On phones, doors use a large single-column scroll layout and the current unlocked door is brought into view when the page loads. Tablets use a two-column scroll layout; desktop keeps the mosaic layout.

## Privacy And Access

The page can be viewed publicly, but door playback requires a signed-in Jellyfin user. The plugin stores opened-door state by normalized Jellyfin username in its plugin configuration. The reset action clears that state for all users for the current year.

## Troubleshooting

### Plugin not in the catalog

Confirm the repository URL, refresh it in Jellyfin, and check that the Jellyfin version matches the plugin ABI in the manifest. A newly published GitHub manifest can take a few minutes to refresh.

### `/adventcalendar` does not open

Confirm the plugin is enabled, restart Jellyfin after installation or update, and verify the configured series and seasons exist.

### A door is missing

Missing episode numbers intentionally remain in their original door position. Add a custom missing-episode message if you want the page to explain the gap.

## Updates

Check **Dashboard** -> **Plugins** for updates, install the new Advent Calendar version, and restart Jellyfin if requested.

## Project Note

This plugin was created 100% with AI. Source, release notes, and issue tracking are available on the [GitHub repository](https://github.com/Lejland/jellyfin-advent-calendar).
