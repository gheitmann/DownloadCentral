# Download Central (dlCentral)

Download search plugin for MediaPortal 1.39, integrated with Moving Pictures and MP-TVSeries.

## Package

`dist/dlCentral-1.0.5.999.mpe1` (2,250,020 bytes, 22 files) installs:

- `dlCentral.dll` to `Plugins\Windows`
- Titan skin (adapted from Blue3wide) with recovered media textures to `Skin\Titan`
- Language files to `Language\dlCentral`

Install from MediaPortal Configuration via *Extensions -> File -> Install package*. Configure download sites in the plugin setup form before using the search view.

## Status

- Built AnyCPU against MediaPortal 1.39: 0 errors; `CompatibleVersion("1.39.0.0")`; assembly/file version 1.0.5.999.
- References updated to 1.39 components: Cornerstone 1.9.0.0, MovingPictures 1.9.7.249, MP-TVSeries 4.5.1.764, Newtonsoft.Json 13.0.0.0, NLog 1.0.0.505, MediaInfo.Wrapper, Common.Utils, Core, Dialogs, Utils.
- Source compatibility: removed duplicate `CookComputing.XmlRpcV2` reference (XmlRpc types come from MovingPictures), qualified `MediaInfo.MediaInfo`/`MediaInfo.StreamKind`, changed dialog child iteration from removed `System.Windows.UIElement` to `GUIControl`.
- Runtime bug fixes: guarded missing `handlers[-1]` in `PluginHandlerManager`; added fallback to the built-in Movies handler on direct launch; skipped `CleanFolder` when `CommPath` is empty.
- MPE1 was built by a small manifest packer because MPEMaker hung on the generated xmp2; static preflight PASS (22 files); x64 client smoke PASS; plugin loads as 1.0.5.999.
- Missing Blue3wide skin PNGs (`dlCentral_Background.png`, `dlCentral_MainOverlay.png`, `dlDialog.png`, `dlItemList.png`) were recovered from the archived `dlcentral1.05.101.zip`; with them the x64 Titan window renders the film-reel background, glass overlay and `dlCentral - Download search` header without exceptions.
- Not configured/tested: no download site is defined on a fresh install, so the search list is empty; site configuration via the setup form and live download/torrent providers were not exercised.
- External helper binaries from the 2011 archive (`WinFTP.exe`, `WinTorrent.exe`, `wodFtpDLX.dll`, `QWait.exe`) are not referenced by the current source and were not bundled.

## Building

Open `dlCentral.csproj` with .NET Framework 4.7.2 and MediaPortal 1.39 references. Skin source is under `GUI\Skins`.

## Licence

GNU GPL; see source headers. Origin: https://code.google.com/archive/p/dlcentral/.
