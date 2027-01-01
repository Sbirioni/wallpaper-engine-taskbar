<p align="center">
  <a href="README.md">English</a> · <b>Русский</b> · <a href="README.uk.md">Українська</a>
</p>

<p align="center">
  <img src="docs/banner-ru.jpg" alt="Wallpaper Engine Taskbar: мини-плеер для обоев прямо на панели задач Windows 11">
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
  <a href="https://github.com/Sbirioni/wallpaper-engine-taskbar/releases/latest/download/WallpaperEngineTaskbar.exe"><img src="https://img.shields.io/badge/%E2%AC%87_%D0%A1%D0%BA%D0%B0%D1%87%D0%B0%D1%82%D1%8C_%D0%B4%D0%BB%D1%8F_Windows_11-1f8f7d?style=for-the-badge" alt="Скачать для Windows 11"></a>
</p>

<p align="center">
  <a href="#возможности">Возможности</a> · <a href="#установка">Установка</a> · <a href="#категории">Категории</a> · <a href="#ограничения">Ограничения</a> · <a href="#участие">Участие</a>
</p>

Смотри, какие обои стоят, переключай их, ставь на паузу и выбирай категорию, не открывая [Wallpaper Engine](https://store.steampowered.com/app/431960/).

## Возможности

| | |
|---|---|
| ⏯️ **Мини-плеер** | Название, обложка, кнопки назад, пауза и вперёд на панели задач. Плейлист не нужен |
| 🗂️ **Свои категории** | Создавай свои, добавляй обои сразу в несколько и листай только внутри выбранной |
| 🔞 **Три уровня** | Обычные, сексуальные и откровенные, чтобы часть обоев не попадалась при переключении |
| 🖼️ **Превью при наведении** | Большая картинка текущих обоев |
| 🎲 **Быстрые действия** | Случайные обои, перезагрузка зависших, звук, страница в Мастерской и папка обоев |
| 📌 **Всегда на месте** | Не пропадает при клике по панели и при открытом «Пуске», прячется в полноэкранных играх |
| 📏 **Компактный режим** | Только обложка и кнопки. Виджет можно двигать вдоль панели |

<p align="center">
  <img src="docs/menus-ru.jpg" alt="Главное меню, фильтр категорий и меню разметки обоев">
</p>

## Установка

Нужны **Windows 11** и **Wallpaper Engine из Steam**.

1. **[Скачай WallpaperEngineTaskbar.exe](https://github.com/Sbirioni/wallpaper-engine-taskbar/releases/latest/download/WallpaperEngineTaskbar.exe)** и положи в папку, куда можно записывать файлы, не в Program Files.
2. Запусти Wallpaper Engine, затем виджет.
3. Чтобы он запускался сам: правый клик → **Запускать с Windows**.

> [!NOTE]
> Файл не подписан, поэтому Windows может предупредить о неизвестном издателе. Можно [собрать самому](#сборка): весь код в одном файле.

> [!TIP]
> Если виджет что-то закрывает, подвинь его пунктами меню **Сдвинуть влево** и **Сдвинуть вправо**.

### Анимация при смене (по желанию)

Если стоит мод Windhawk [Fast Wallpaper Switcher](https://windhawk.net/mods/fast-wallpaper-switcher) в режиме Wallpaper Engine, клик по обложке открывает его карусель, а обои меняются с его анимацией. Включить или выключить её можно в меню виджета, пункт **Анимация…**.

## Категории

1. Правый клик → **Разметить эти обои…** → **Новая категория…**
2. Отметь категории для текущих обоев.
3. Кнопкой-воронкой выбери, между какими обоями переключаться.

С фильтром обои меняются без анимации мода.

Категории хранятся в `categories.json` рядом с программой. Чтобы переименовать или удалить категорию, закрой виджет и поправь этот файл.

## Ограничения

- Только первый монитор
- Только обои из Мастерской, без собственных проектов
- Wallpaper Engine не сообщает о паузе и отключении звука, поэтому виджет знает только о том, что включил сам
- Пока проверено на одном компьютере. Если у тебя что-то не так, [сообщи](https://github.com/Sbirioni/wallpaper-engine-taskbar/issues/new/choose)

<details>
<summary><b>Что он трогает и как его удалить</b></summary>

<br>

Сам виджет в интернет не выходит. Он читает `config.json` Wallpaper Engine и папку Мастерской и управляет программой через её [командную строку](https://help.wallpaperengine.io/en/functionality/cli.html).

| Что | Где |
|---|---|
| Настройки | `HKCU\Software\wallpaper-engine-taskbar` |
| Категории | `categories.json` рядом с программой |
| **Запускать с Windows** | запись в обычном разделе автозапуска `Run` |

Если запущен виджет Spotify из WinRust, он тоже удерживается поверх панели.

Чтобы удалить, выключи **Запускать с Windows**, закрой виджет и удали его папку.

</details>

## Сборка

Ничего ставить не нужно: скрипт использует компилятор C#, который уже есть в Windows.

```powershell
git clone https://github.com/Sbirioni/wallpaper-engine-taskbar.git
cd wallpaper-engine-taskbar
powershell -ExecutionPolicy Bypass -File build.ps1
```

Потом запускается самопроверка (`0` значит, что всё в порядке). Ей нужен Wallpaper Engine с обоями из Мастерской на первом мониторе.

## Участие

Форки, идеи и pull request приветствуются. Больше всего помогут поддержка нескольких мониторов и новые языки. Начни с [CONTRIBUTING.md](CONTRIBUTING.md), писать можно и по-русски.

[Сообщить об ошибке или предложить идею](https://github.com/Sbirioni/wallpaper-engine-taskbar/issues/new/choose) · [Сделать форк](https://github.com/Sbirioni/wallpaper-engine-taskbar/fork) · [Написать мне в Discord: **sbirioni**](https://discord.com/users/629764813584728087)

## Лицензия

[MIT](LICENSE): можно пользоваться, менять и распространять, сохранив текст лицензии. Проект не связан с Wallpaper Engine и Valve. Картинки выше собраны из настоящего виджета, обои на них взяты из Мастерской Steam и принадлежат их авторам: [Fujiyama - Japan](https://steamcommunity.com/sharedfiles/filedetails/?id=1913713371), [RED TOKYO](https://steamcommunity.com/sharedfiles/filedetails/?id=1931774782), [Retro Porsche in rain](https://steamcommunity.com/sharedfiles/filedetails/?id=1163613995), [China town](https://steamcommunity.com/sharedfiles/filedetails/?id=1858623984), [Snowy BRZ](https://steamcommunity.com/sharedfiles/filedetails/?id=1903471023).
