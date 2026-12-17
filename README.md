# Download Central (dlCentral)

Download search plugin for MediaPortal 1.39 with Moving Pictures and MP-TVSeries integration.

## Package

`dist/dlCentral-1.0.5.999.mpe1` (2,250,152 bytes, 22 files) installs `dlCentral.dll`, Titan skin files/media and language files.

## Status

- AnyCPU build against MediaPortal 1.39: 0 errors; `CompatibleVersion("1.39.0.0")`; version 1.0.5.999.
- Preflight and x64 client smoke PASS. Missing Blue3wide skin PNGs were recovered from the archived 1.05.101 package and used for the Titan skin.
- Configured x64 Titan test: `dlCentral.xml` with `Local Torrent Test` (Torrent, assigned remote/local dirs and comm path) renders `dlCentral - Download search`, `1 Site(s)`, the selected `Local Torrent Test` entry and `Torrent Search` without exceptions or error dialogs.
- Source fixes: included and updated the previously omitted `MovieHandler.cs` (`Movies` fallback handler), initialized its `MediaDetail`, fixed `handlers[-1]` KeyNotFoundException, added direct-launch handler fallback and null `CommPath` cleanup, qualified MediaInfo types and replaced removed `UIElement` dialog loop.
- Not tested: live torrent/download provider responses (legacy provider host names are hardcoded in source) and real FTP/download helper flow.

## Building

Open `dlCentral.csproj` with .NET Framework 4.7.2 and MediaPortal 1.39 references; skin sources are under `GUI\Skins`.

## Licence

GNU GPL; see source headers. Origin: https://code.google.com/archive/p/dlcentral/.
