# VRISING VIVA

VRISING VIVA is a client package for a custom V Rising server. It includes dungeon and boss visuals, a group interface, and support for custom weapon-enchanting and awakening items.

## Thunderstore review · 0.10.351

The client package bundles a modified build of Progenitor for custom item registration and synchronization. The installer, package downloader, updater, and remote mod management implementations were removed from this client build. Some compatibility types and inert method signatures remain in the source. The BepInEx preloader extracts the bundled runtime on startup.

The client was tested against a local copy of the server world with the original server-side Progenitor and WolfDashMechanic 0.10.348. It connected and displayed the correct names and icons for the three seals and the Awakening Fragment.

- [Thunderstore package](https://thunderstore.io/c/v-rising/p/Victor212/VRISING_VIVA/)
- [Progenitor source changes and reproduction instructions](review/0.10.351/README.md)
