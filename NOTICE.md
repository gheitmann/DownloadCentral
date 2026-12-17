# Origin and licence

This repository contains a MediaPortal 1.39 port of **Download Central (dlCentral)** by Gup, originally hosted at https://code.google.com/p/dlcentral/ and archived at https://code.google.com/archive/p/dlcentral/.

The original project is distributed under the GNU General Public License; these port changes are distributed under the same licence.

Changes for this port:
- target framework .NET Framework 4.7.2; MediaPortal 1.39 component references
- `CompatibleVersion` updated to 1.39.0.0; assembly/file version 1.0.5.999
- `System.Windows.UIElement` dialog loop replaced with `GUIControl`; `MediaInfo` types qualified for MediaInfo.Wrapper
- fixed KeyNotFoundException for missing temporary plugin handler and null `CommPath` cleanup
- Titan skin and media textures added (recovered from archived release zip); clean MPE1 manifest built with `InstallFiles` sections
