# VIVA item runtime

This downstream build is based on Progenitor revision
`45f53178dc413ed9439756064980942e8b626724`. Original work © 2026 Progenitor
contributors. This distribution contains the modified source, the upstream
license, and the upstream notice.

The runtime keeps custom item registration, prefab synchronization, and save
safety. The source distribution omits the package installer, updater and
remote management implementations. Some shared data types and inert method
signatures remain for compatibility with the item runtime and its UI.
Locally provisioned content plugins load at startup.

The BepInEx preloader extracts the Core bundled with this package. Its archive
accepts only the Core assembly, notices, and JSON address maps. It cannot place
third-party plugins or apply queued plugin actions.

## Build

Use the .NET 8 SDK and the BepInEx and IL2CPP references from a V Rising
installation. Set `VRISING_GAME_DIR` to the directory that contains the
installation's `BepInEx` folder. Build the projects below from this archive:

```powershell
dotnet build src/Progenitor.Core/Progenitor.Core.csproj -c Release -p:ProgenitorVersion=2026.10.161.2
dotnet build src/Progenitor.Bootstrap/Progenitor.Bootstrap.csproj -c Release -p:ProgenitorVersion=2026.10.161.2
dotnet build src/Progenitor.Preloader/Progenitor.Preloader.csproj -c Release -p:ProgenitorVersion=2026.10.161.2
```
