# Download Central (dlCentral)

## Original project

- Original repository: https://code.google.com/archive/p/dlcentral/
- Original author(s): Gup
- Licence: GNU General Public License (source headers).
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Download search plugin for MediaPortal 1.39 with Moving Pictures and MP-TVSeries integration.

## Package

`dist/dlCentral-1.0.6.0-MP139.mpe1` (132,618 bytes, 5 files) installs `dlCentral.dll`, `CookComputing.XmlRpcV2.dll` and the language files. The plugin layouts and media are owned by the maintained MediaPortal 1.39 skins.

## Status

- AnyCPU build against MediaPortal 1.39: 0 errors; `CompatibleVersion("1.39.0.0")`; package version 1.0.6.0.
- Preflight and x64 client smoke PASS. Missing Blue3wide skin PNGs were recovered from the archived 1.05.101 package and used for the Titan skin.
- Configured x64 Titan test: `dlCentral.xml` with `Local Torrent Test` (Torrent, assigned remote/local dirs and comm path) renders `dlCentral - Download search`, `1 Site(s)`, the selected `Local Torrent Test` entry and `Torrent Search` without exceptions or error dialogs.
- Source fixes: included and updated the previously omitted `MovieHandler.cs` (`Movies` fallback handler), initialized its `MediaDetail`, fixed `handlers[-1]` KeyNotFoundException, added direct-launch handler fallback and null `CommPath` cleanup, qualified MediaInfo types and replaced removed `UIElement` dialog loop.
- Not tested: live torrent/download provider responses (legacy provider host names are hardcoded in source) and real FTP/download helper flow.

## Building

Open `dlCentral.csproj` with .NET Framework 4.7.2 and MediaPortal 1.39 references; skin sources are under `GUI\Skins`.

## Licence

GNU GPL; see source headers. Origin: https://code.google.com/archive/p/dlcentral/.

## Skins

The package ships only the plugin payload and no `%Skin%` files. The maintained
MediaPortal 1.39 skins carry this plugin's layouts and media.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (DownloadCentral, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![DownloadCentral - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![DownloadCentral - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![DownloadCentral - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![DownloadCentral - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
