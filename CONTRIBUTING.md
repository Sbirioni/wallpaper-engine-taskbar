# Contributing

Thanks for helping! Issues and pull requests are fine in English, Russian or Ukrainian.

## Change the code

1. Fork the repository and make a branch.
2. Edit `WallpaperEngineTaskbar.cs`. It is C# 5, the version the compiler in Windows understands, so no `$"..."` strings or `?.`.
3. Close the running widget and run `build.ps1`. The self-check must end with `0`.
4. Try it on your taskbar and open a pull request that says what changed and how you checked it.

For a large change, open an issue first so we can agree on it.

## Add a language

All texts are in the `Text` class at the top of the source file. Add your language code to `Languages`, a translation to every line of `All`, and choose its column in `T`.

## Good first tasks

- Several monitors: only `Monitor0` is read now, see `Engine.CurrentId`
- Wallpapers from your own projects: only the Workshop folder is listed, see `Engine.List`
