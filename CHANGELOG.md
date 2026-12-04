# Changelog

## 1.7.0.1 - 2026-12-04

Fixed:

- remove watched calendar items immediately during sync and prevent watched items from being re-added
- allow items to return on a later sync if their watched status is reset

## 1.7.0.0 - 2026-12-04

Added:

- create private, year-specific Advent Calendar playlists for selected Jellyfin users
- include the active Series or Movie Mode calendar and add multiple playlist-only series
- sync the current day's items manually or automatically each day at 00:05
- optionally remove watched managed items the following day while retaining unwatched catch-up items
- choose configured or stable-random ordering when multiple shows contribute items for one day
- clear all playlists managed by the plugin

Improved:

- target stable Jellyfin 12 natively
- group the admin page into clear, conditional sections
- select allowed calendar users from Jellyfin user checkboxes instead of typing usernames
- keep the Movie library selector visible whenever Movie Mode is enabled

## 1.6.2.12 - 2026-10-20

Fixed:

- render the phone and tablet background in a dedicated fixed layer, avoiding mobile Safari background disappearance and incorrect zoom while scrolling


## 1.6.2.11 - 2026-10-20

Improved:

- keep the page background fixed while closed doors on phones and tablets use a subtle transparent tint instead of repeating cropped background fragments
- make the desktop calendar scale fluidly with browser zoom while keeping the header and door mosaic proportionate and within the available viewport


## 1.6.2.7 - 2026-10-05

Fixed:

- use Jellyfin adaptive HLS playback inside the calendar when a browser cannot decode the original video, including H.265 content
- keep the calendar video overlay in place instead of redirecting to, or embedding, the full Jellyfin interface

Added:

- bundle `hls.js` 1.7.3 under its Apache-2.0 license for inline HLS playback in browsers without native HLS support


## 1.6.2.0 - 2026-10-05

Added and improved:

- add a responsive scrolling calendar layout: one large door per row on phones and two columns on tablets, while desktop keeps the existing mosaic
- automatically bring today's unlocked door into view once when the calendar loads on a phone
- keep closed-door backdrop fragments aligned with the fixed page background while scrolling
- retain opened-door artwork across mobile resize and orientation changes


## 1.6.0.1 - 2026-09-14

Fixed:

- restore the full-page no-Die-Hard notice by returning an explicit unavailable flag instead of relying on message text
- version the calendar CSS and JavaScript asset URLs so Jellyfin clients receive updated frontend behavior after a plugin update


## 1.6.0.0 - 2026-09-14

Added and improved:

- add Die Hard Mode, which searches all Jellyfin movies for titles containing `Die Hard`, saves a shuffled marathon order, and repeats matching films across the configured doors
- show a Jellyfin admin alert when no Die Hard movies are available and a playful full-page cancellation notice when a user tries to open a door
- keep global door-count and opening-date controls visible in both Series Mode and Movie Mode
- place Movie Mode reshuffle and assignment status beside Save for a clearer configuration flow


## 1.5.6.0 - 2026-09-14

Added:

- add Studio as a Movie Mode source, with a searchable Jellyfin-derived studio list and a compact clear control
- retain the existing Movie library, Tag, and Movie library and tag source options


## 1.5.5.1 - 2026-09-09

Fixed:

- move Movie library and Movie tag clear buttons beside their dropdowns so they no longer overlap Jellyfin's native select arrow


## 1.5.5.0 - 2026-09-08

Added and improved:

- add a Movie library and tag source that only assigns movies matching both selections
- add clear Movie Mode assignment status, saved-count summary, and actionable reshuffle errors
- prevent reshuffling an unsaved Movie Mode source selection

## 1.5.4.0 - 2026-09-08

Changed:

- show the assigned Movie Mode count after a Save-triggered assignment as well as after Reshuffle movies
- replace full-width Movie library and Movie tag clear buttons with compact red clear icons inside each selector

## 1.5.3.0 - 2026-09-08

Changed:

- restore the proven 1.4.11.0 Movie Mode behavior
- show assigned-movie count only after the administrator uses Reshuffle movies
- add separate clear controls for Movie library and Movie tag selections

## 1.4.11.0 - 2026-09-08

Fixed:

- render the Movie Mode mystery artwork once as a continuous background behind transparent closed doors instead of repeating it inside every door

## 1.4.9.0 - 2026-09-04

Fixed:

- render custom Movie Mode backgrounds as one continuous image behind transparent unopened doors instead of repeating the full image in every door

## 1.4.8.0 - 2026-09-04

Fixed:

- include Movie Mode status in the authenticated calendar state so newly opened movie doors refresh the page backdrop immediately

## 1.4.7.0 - 2026-09-04

Fixed:

- refresh the Movie Mode page background from the saved server state immediately after opening a movie door

## 1.4.6.0 - 2026-09-04

Fixed:

- update the Movie Mode page background immediately for every newly opened movie door without a page reload

## 1.4.5.0 - 2026-09-04

Fixed:

- keep the configured Series Mode backdrop visible after opening an episode door; Movie Mode retains its latest-opened-movie backdrop behavior

## 1.4.4.0 - 2026-09-03

Added and fixed:

- add a dedicated Advent Calendar browser-tab icon
- preserve Movie Mode assignments when saving unrelated settings
- support Jellyfin 12 current authorization format; published separately as a beta-tested GitHub prerelease


## 1.4.3.0 - 2026-09-03

Security and documentation:

- restrict custom background, reset, reshuffle, and content-selection endpoints to Jellyfin administrators
- allowlist the custom background filename before serving it
- add a public security policy and document Movie Mode and custom backgrounds


## 1.4.2.0 - 2026-09-02

Fixed:

- store uploaded custom backgrounds as server files instead of plugin configuration data
- restore automatic backgrounds immediately when the custom background is removed
- keep an uploaded custom background visible after Movie Mode doors are opened

## 1.4.1.0 - 2026-09-02

Fixed:

- repaired the admin configuration page after custom background support

## 1.4.0.0 - 2026-09-02

Added:

- shared custom calendar background upload and removal
- Movie Mode can be saved without a configured series or season

## 1.3.3.0 - 2026-09-02

Fixed in this release:

- resetting opened doors also clears each users remembered Movie Mode backdrop

## 1.3.2.0 - 2026-09-02

Fixed in this release:

- after opening a movie, remaining closed doors now sync as a seamless continuation of the selected movie backdrop

## 1.3.1.0 - 2026-09-02

Fixed in this release:

- each unopened Movie Mode door now displays the complete mystery-cinema artwork instead of a cropped page fragment

## 1.3.0.0 - 2026-09-02

Added in this test release:

- Movie Mode with Jellyfin movie library or tag selection
- persisted random movie-to-door assignments and manual reshuffle
- mystery-cinema artwork, movie primary images, and per-user movie backdrops

## 1.2.0.0 - 2026-09-02

Added in this release:

- configurable recurring date for door 1, defaulting to December 1
- calendar windows can continue into the following month or year while keeping earlier doors available

## 1.1.2.0 - 2026-08-31

Changed in this release:

- admin Save button remains the Jellyfin primary blue action
- Open advent calendar page button is now green
- Close all opened doors button is now red


## 1.1.1.0 - 2026-08-26

Added in this release:

- version bump to force a clearly newer test package
- no intended behavior change from `1.1.0.0`
- packaged specifically to help verify frontend asset refresh on another Jellyfin server

## 1.1.0.0 - 2026-08-26

Added in this release:

- series picker workflow with exact-name validation in the admin page
- season number input with default season `1`
- multiple season support with sequential door mapping across seasons
- missing episode numbers preserved in place instead of shifting later doors
- signed-out user message page instead of a raw unauthorized failure
- visible calendar title plus series and season labels
- per-user opened-door memory for signed-in Jellyfin users
- optional username allowlisting
- fullscreen playback preference in the admin page

## 1.0.0.0 - 2026-08-24

Initial unofficial release.

Included in this release:

- custom `/adventcalendar` route
- season-based advent calendar doors
- optional separate series backdrop source
- remembered opened doors with admin reset
- dual-confirm reset flow
- optional custom global missing-episode message
- themed door layout with backdrop-matched closed doors
- standalone route handling for direct access and subpath installs
- release zip and third-party repository manifest template
