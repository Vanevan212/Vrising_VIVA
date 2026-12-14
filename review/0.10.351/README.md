# Progenitor runtime in VRISING VIVA 0.10.351

This directory documents the modified Progenitor runtime bundled with the VRISING VIVA client.
The upstream base is [Progenitor 45f53178dc41](https://github.com/VRising-Modders/Progenitor/tree/45f53178dc413ed9439756064980942e8b626724).
The upstream [license](LICENSE) and [notice](NOTICE) apply to the corresponding source.

The client uses this runtime to register and synchronize custom items, including the three weapon-enchanting seals
and the Awakening Fragment. The mod installation, download, upgrade, and remote management implementations
were removed from this build. Some compatibility types and inert signatures remain. The package's BepInEx
preloader extracts its bundled runtime and fixed support files during startup.

- [Build instructions and runtime scope](overrides/VIVA-ITEM-RUNTIME.md)
- [Handshake changes](overrides/src/Progenitor.Core/Networking/Handshake.cs)
- [Preloader entry point](overrides/src/Progenitor.Preloader/Patcher.cs)
- [Source files omitted from the bundled projects](omitted-source-files.txt)
- [Original package listing](https://thunderstore.io/c/v-rising/p/Victor212/VRISING_VIVA/)

## Reconstruct the corresponding source

The `overrides` directory contains the changed files from the package's `Progenitor-VIVA-Source.zip`. The remaining
files come from the pinned upstream archive. The manifest lists every expected file and its SHA-256.

1. Download the [pinned upstream source ZIP](https://codeload.github.com/VRising-Modders/Progenitor/zip/45f53178dc413ed9439756064980942e8b626724).
2. From this directory, run `python reconstruct_source.py upstream.zip reconstructed-source` with the downloaded ZIP path.
3. Follow `VIVA-ITEM-RUNTIME.md` in the reconstructed directory to build the runtime.

The reconstruction verifies the contents of every file against the copy inside the distributed package.
The SHA-256 of the original bundled source ZIP is `fe4404ea9d87ca4916402d94fd30c0453d970b2207400a6d170a3d95adab7f7c`.
