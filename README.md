# Download Central (dlCentral)

Download search plugin for MediaPortal 1.39 with Moving Pictures and MP-TVSeries integration.

## Package

`dist/dlCentral-1.0.5.999.mpe1` (2,250,020 bytes, 22 files) installs `dlCentral.dll`, Titan skin files/media and language files.

## Status

- AnyCPU build against MediaPortal 1.39: 0 errors; `CompatibleVersion("1.39.0.0")`; version 1.0.5.999.
- Preflight and x64 client smoke PASS; x64 Titan window renders the film-reel background, overlay and `dlCentral - Download search` header without errors.
- Fresh install has no download sites configured, so the search list is empty; site setup and live download/torrent providers were not tested.

## Building

Open `dlCentral.csproj` with .NET Framework 4.7.2 and MediaPortal 1.39 references; skin sources are under `GUI\Skins`.

## Licence

GNU GPL; see source headers. Origin: https://code.google.com/archive/p/dlcentral/.
