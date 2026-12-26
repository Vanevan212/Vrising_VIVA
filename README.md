# VRISING VIVA

VRISING VIVA is a client package for a custom V Rising server. It includes dungeon and boss visuals, a group interface, and support for custom weapon-enchanting and awakening items.

## Launcher para Windows

[Baixar o instalador VRISING VIVA 1.1.4](https://github.com/Vanevan212/Vrising_VIVA/releases/download/viva-launcher-1.1.4/VRISING-VIVA-Setup.exe)

Se você já usa uma versão anterior do launcher, feche o jogo e o launcher antes de executar o instalador. Essa atualização do launcher preserva o perfil e os dados locais. As próximas atualizações dos mods continuam disponíveis pelo botão de atualização do launcher.

O launcher prepara cada perfil em uma pasta própria e só o ativa depois de concluir a cópia. A versão 1.1.4 verifica no log se o Progenitor carregou e avisa quando a inicialização ainda não foi confirmada.

## Thunderstore review · 0.10.351

The client package bundles a modified build of Progenitor for custom item registration and synchronization. The installer, package downloader, updater, and remote mod management implementations were removed from this client build. Some compatibility types and inert method signatures remain in the source. The BepInEx preloader extracts the bundled runtime on startup.

The client was tested against a local copy of the server world with the original server-side Progenitor and WolfDashMechanic 0.10.348. It connected and displayed the correct names and icons for the three seals and the Awakening Fragment.

- [Thunderstore package](https://thunderstore.io/c/v-rising/p/Victor212/VRISING_VIVA/)
- [Progenitor source changes and reproduction instructions](review/0.10.351/README.md)
