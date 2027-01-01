<p align="center">
  <b>English</b> · <a href="README.ru.md">Русский</a> · <a href="README.uk.md">Українська</a>
</p>

<p align="center">
  <img src="docs/banner-en.jpg" alt="Wallpaper Engine Taskbar: a mini player for your wallpapers, right on the Windows 11 taskbar">
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Windows-11-1f8f7d?labelColor=1b1c20" alt="Windows 11">
  <img src="https://img.shields.io/badge/Wallpaper_Engine-Steam-1f8f7d?labelColor=1b1c20&logo=steam&logoColor=white" alt="Wallpaper Engine on Steam">
  <img src="https://img.shields.io/badge/C%23-WPF-1f8f7d?labelColor=1b1c20" alt="C# WPF">
  <img src="https://img.shields.io/badge/languages-EN_|_RU_|_UK-1f8f7d?labelColor=1b1c20" alt="English, Russian, Ukrainian">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-1f8f7d?labelColor=1b1c20" alt="MIT license"></a>
  <a href="https://discord.com/users/629764813584728087"><img src="https://img.shields.io/badge/Discord-sbirioni-5865F2?labelColor=1b1c20&logo=discord&logoColor=white" alt="Discord: sbirioni"></a>
</p>

<p align="center">
  <a href="https://github.com/Sbirioni/wallpaper-engine-taskbar/releases/latest/download/WallpaperEngineTaskbar.exe"><img src="https://img.shields.io/badge/%E2%AC%87_Download_for_Windows_11-1f8f7d?style=for-the-badge" alt="Download for Windows 11"></a>
</p>

<p align="center">
  <a href="#features">Features</a> · <a href="#install">Install</a> · <a href="#categories">Categories</a> · <a href="#limitations">Limitations</a> · <a href="#contributing">Contributing</a>
</p>

See what is playing, go to the previous or next wallpaper, pause it or filter by category, all without opening [Wallpaper Engine](https://store.steampowered.com/app/431960/).

## Features

| | |
|---|---|
| ⏯️ **Mini player** | Title, cover, previous, pause and next on the taskbar. No playlist needed |
| 🗂️ **Your categories** | Make your own, put a wallpaper in several, and switch only within the one you choose |
| 🔞 **Three levels** | Ordinary, suggestive and explicit, to keep some wallpapers out of the rotation |
| 🖼️ **Preview on hover** | A large picture of the current wallpaper |
| 🎲 **Quick actions** | Random wallpaper, reload a stuck one, mute, open its Workshop page or folder |
| 📌 **Stays in place** | Does not vanish when you click the taskbar or open Start, and hides in full-screen games |
| 📏 **Compact mode** | Cover and buttons only. The widget can be moved along the taskbar |

<p align="center">
  <img src="docs/menus-en.jpg" alt="The main menu, the category filter and the menu for tagging a wallpaper">
</p>

## Install

You need **Windows 11** and **Wallpaper Engine from Steam**.

1. **[Download WallpaperEngineTaskbar.exe](https://github.com/Sbirioni/wallpaper-engine-taskbar/releases/latest/download/WallpaperEngineTaskbar.exe)** and put it in a folder you can write to, not in Program Files.
2. Start Wallpaper Engine, then the widget.
3. Right-click the widget and turn on **Start with Windows** if you want it.

> [!NOTE]
> The exe is not signed, so Windows may warn about an unknown publisher. You can also [build it yourself](#build): it is one source file.

> [!TIP]
> If the widget covers something, use **Move left** and **Move right** in its menu.

### Animated switching (optional)

With the Windhawk mod [Fast Wallpaper Switcher](https://windhawk.net/mods/fast-wallpaper-switcher), set to its Wallpaper Engine mode, a click on the cover opens the mod's picker, and wallpapers change with its animations. Turn this on or off under **Animation…** in the widget menu.

## Categories

1. Right-click → **Tag this wallpaper…** → **New category…**
2. Tick the categories for the current wallpaper.
3. Use the funnel button to choose what the widget switches between.

While a filter is on, wallpapers change without the mod's animations.

Categories are kept in `categories.json` next to the exe. To rename or delete one, close the widget and edit that file.

## Limitations

- Only the first monitor
- Only Workshop wallpapers, not your own projects
- Wallpaper Engine does not report pause and mute, so the widget only knows about the changes it made itself
- Tested on one computer so far. If something is wrong on yours, please [report it](https://github.com/Sbirioni/wallpaper-engine-taskbar/issues/new/choose)

<details>
<summary><b>What it touches, and how to remove it</b></summary>

<br>

The widget makes no network requests of its own. It reads Wallpaper Engine's `config.json` and the Workshop folder, and controls it through its [command line](https://help.wallpaperengine.io/en/functionality/cli.html).

| What | Where |
|---|---|
| Settings | `HKCU\Software\wallpaper-engine-taskbar` |
| Categories | `categories.json` next to the exe |
| **Start with Windows** | a value in the usual `Run` key |

If the Spotify widget of WinRust is running, this widget also keeps that one above the taskbar.

To remove it, turn off **Start with Windows**, close the widget and delete its folder.

</details>

## Build

Nothing to install: the script uses the C# compiler that comes with Windows.

```powershell
git clone https://github.com/Sbirioni/wallpaper-engine-taskbar.git
cd wallpaper-engine-taskbar
powershell -ExecutionPolicy Bypass -File build.ps1
```

It then runs a self-check (`0` means OK), which needs Wallpaper Engine with a Workshop wallpaper on the first monitor.

## Contributing

Forks, ideas and pull requests are welcome. Support for several monitors and new languages would help the most. Start with [CONTRIBUTING.md](CONTRIBUTING.md).

[Report a bug or suggest an idea](https://github.com/Sbirioni/wallpaper-engine-taskbar/issues/new/choose) · [Fork the project](https://github.com/Sbirioni/wallpaper-engine-taskbar/fork) · [Write to me on Discord: **sbirioni**](https://discord.com/users/629764813584728087)

## License

[MIT](LICENSE): use it, change it and share it, just keep the license notice. Not affiliated with Wallpaper Engine or Valve. The pictures above are composed from the real widget; the wallpapers in them are from the Steam Workshop and belong to their authors: [Fujiyama - Japan](https://steamcommunity.com/sharedfiles/filedetails/?id=1913713371), [RED TOKYO](https://steamcommunity.com/sharedfiles/filedetails/?id=1931774782), [Retro Porsche in rain](https://steamcommunity.com/sharedfiles/filedetails/?id=1163613995), [China town](https://steamcommunity.com/sharedfiles/filedetails/?id=1858623984), [Snowy BRZ](https://steamcommunity.com/sharedfiles/filedetails/?id=1903471023).
