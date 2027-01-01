# Wallpaper Engine Taskbar

A mini player for [Wallpaper Engine](https://store.steampowered.com/app/431960/) that sits on the Windows 11 taskbar: preview, title, previous / pause / next.

[Русский](README.ru.md)

![The widget with its menus](docs/screenshot.png)

## Features

- Previous, pause, next and random wallpaper without opening Wallpaper Engine or making a playlist
- Your own categories; a wallpaper can be in several of them
- Three levels (ordinary, suggestive, explicit), so you can keep some wallpapers out of the rotation
- Large preview on hover, compact mode
- Reload a stuck wallpaper, mute, open its Workshop page or folder
- Stays visible when you click the taskbar or open Start
- English, Russian and Ukrainian

With the Windhawk mod [Fast Wallpaper Switcher](https://windhawk.net/mods/fast-wallpaper-switcher), set to its Wallpaper Engine mode, a click on the preview opens the mod's picker, and wallpapers change with its animations. This is optional.

## Install

You need Windows 11 and the Steam version of Wallpaper Engine.

1. Download `WallpaperEngineTaskbar.exe` from Releases and put it in a folder you can write to, not in Program Files.
2. Start Wallpaper Engine, then the widget.
3. Right-click the widget and turn on **Start with Windows** if you want it.

The exe is not signed, so Windows may warn about an unknown publisher. You can also [build it yourself](#build).

If the widget covers something, move it with **Move left** and **Move right** in its menu.

## Categories

Right-click → **Tag this wallpaper…** → **New category…**, then tick the categories for the current wallpaper. The funnel button chooses what the widget switches between. While a filter is on, wallpapers change without the mod's animations.

Categories are kept in `categories.json` next to the exe. Edit that file while the widget is closed to rename or delete a category.

## Limitations

- Only the first monitor
- Only Workshop wallpapers, not your own projects
- Wallpaper Engine does not report pause and mute, so the widget only knows about the changes it made itself
- Tested on one computer so far. Please [open an issue](../../issues) if something is wrong on yours

## What it touches

The widget makes no network requests of its own. It reads Wallpaper Engine's `config.json` and the Workshop folder, and controls it through its [command line](https://help.wallpaperengine.io/en/functionality/cli.html). Settings are in `HKCU\Software\wallpaper-engine-taskbar`; **Start with Windows** adds a value to the usual `Run` key. If the Spotify widget of WinRust is running, this widget also keeps that one above the taskbar.

To remove it, turn off **Start with Windows**, close the widget and delete its folder.

## Build

Nothing to install: the script uses the C# compiler that comes with Windows.

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

It then runs a self-check (`0` means OK), which needs Wallpaper Engine with a Workshop wallpaper on the first monitor.

## License

[MIT](LICENSE). Not affiliated with Wallpaper Engine or Valve. The wallpapers in the screenshot were drawn for it.
