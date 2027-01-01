<p align="center">
  <a href="README.md">English</a> · <a href="README.ru.md">Русский</a> · <b>Українська</b>
</p>

<p align="center">
  <img src="docs/banner-uk.jpg" alt="Wallpaper Engine Taskbar: мініплеєр для шпалер просто на панелі завдань Windows 11">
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
  <a href="https://github.com/Sbirioni/wallpaper-engine-taskbar/releases/latest/download/WallpaperEngineTaskbar.exe"><img src="https://img.shields.io/badge/%E2%AC%87_%D0%97%D0%B0%D0%B2%D0%B0%D0%BD%D1%82%D0%B0%D0%B6%D0%B8%D1%82%D0%B8_%D0%B4%D0%BB%D1%8F_Windows_11-1f8f7d?style=for-the-badge" alt="Завантажити для Windows 11"></a>
</p>

<p align="center">
  <a href="#можливості">Можливості</a> · <a href="#встановлення">Встановлення</a> · <a href="#категорії">Категорії</a> · <a href="#обмеження">Обмеження</a> · <a href="#участь">Участь</a>
</p>

Дивись, які шпалери стоять, перемикай їх, став на паузу й обирай категорію, не відкриваючи [Wallpaper Engine](https://store.steampowered.com/app/431960/).

## Можливості

| | |
|---|---|
| ⏯️ **Мініплеєр** | Назва, обкладинка, кнопки назад, пауза й вперед на панелі завдань. Плейлист не потрібен |
| 🗂️ **Власні категорії** | Створюй свої, додавай шпалери одразу до кількох і гортай лише всередині обраної |
| 🔞 **Три рівні** | Звичайні, сексуальні та відверті, щоб частина шпалер не траплялася під час перемикання |
| 🖼️ **Перегляд при наведенні** | Велика картинка поточних шпалер |
| 🎲 **Швидкі дії** | Випадкові шпалери, перезавантаження завислих, звук, сторінка в Майстерні й папка шпалер |
| 📌 **Завжди на місці** | Не зникає після кліку по панелі та з відкритим «Пуском», ховається в повноекранних іграх |
| 📏 **Компактний режим** | Лише обкладинка й кнопки. Віджет можна рухати вздовж панелі |

<p align="center">
  <img src="docs/menus-uk.jpg" alt="Головне меню, фільтр категорій і меню позначення шпалер">
</p>

## Встановлення

Потрібні **Windows 11** і **Wallpaper Engine зі Steam**.

1. **[Завантаж WallpaperEngineTaskbar.exe](https://github.com/Sbirioni/wallpaper-engine-taskbar/releases/latest/download/WallpaperEngineTaskbar.exe)** і поклади в папку, куди можна записувати файли, не в Program Files.
2. Запусти Wallpaper Engine, потім віджет.
3. Щоб він запускався сам: правий клік → **Запускати з Windows**.

> [!NOTE]
> Файл не підписаний, тому Windows може попередити про невідомого видавця. Можна [зібрати самому](#збірка): увесь код в одному файлі.

> [!TIP]
> Якщо віджет щось закриває, посунь його пунктами меню **Посунути ліворуч** і **Посунути праворуч**.

### Анімація під час зміни (за бажанням)

Якщо встановлено мод Windhawk [Fast Wallpaper Switcher](https://windhawk.net/mods/fast-wallpaper-switcher) у режимі Wallpaper Engine, клік по обкладинці відкриває його карусель, а шпалери змінюються з його анімацією. Увімкнути чи вимкнути її можна в меню віджета, пункт **Анімація…**.

## Категорії

1. Правий клік → **Позначити ці шпалери…** → **Нова категорія…**
2. Познач категорії для поточних шпалер.
3. Кнопкою-лійкою обери, між якими шпалерами перемикатися.

З фільтром шпалери змінюються без анімації мода.

Категорії зберігаються в `categories.json` поруч із програмою. Щоб перейменувати чи видалити категорію, закрий віджет і виправ цей файл.

## Обмеження

- Лише перший монітор
- Лише шпалери з Майстерні, без власних проєктів
- Wallpaper Engine не повідомляє про паузу та вимкнення звуку, тому віджет знає лише про те, що ввімкнув сам
- Поки перевірено на одному комп’ютері. Якщо в тебе щось не так, [повідом](https://github.com/Sbirioni/wallpaper-engine-taskbar/issues/new/choose)

<details>
<summary><b>Що він чіпає і як його видалити</b></summary>

<br>

Сам віджет в інтернет не виходить. Він читає `config.json` Wallpaper Engine і папку Майстерні та керує програмою через її [командний рядок](https://help.wallpaperengine.io/en/functionality/cli.html).

| Що | Де |
|---|---|
| Налаштування | `HKCU\Software\wallpaper-engine-taskbar` |
| Категорії | `categories.json` поруч із програмою |
| **Запускати з Windows** | запис у звичайному розділі автозапуску `Run` |

Якщо запущено віджет Spotify з WinRust, він теж утримується поверх панелі.

Щоб видалити, вимкни **Запускати з Windows**, закрий віджет і видали його папку.

</details>

## Збірка

Нічого встановлювати не треба: скрипт використовує компілятор C#, який уже є у Windows.

```powershell
git clone https://github.com/Sbirioni/wallpaper-engine-taskbar.git
cd wallpaper-engine-taskbar
powershell -ExecutionPolicy Bypass -File build.ps1
```

Потім запускається самоперевірка (`0` означає, що все гаразд). Їй потрібен Wallpaper Engine зі шпалерами з Майстерні на першому моніторі.

## Участь

Форки, ідеї та pull request вітаються. Найбільше допоможуть підтримка кількох моніторів і нові мови. Почни з [CONTRIBUTING.md](CONTRIBUTING.md), писати можна й українською.

[Повідомити про помилку або запропонувати ідею](https://github.com/Sbirioni/wallpaper-engine-taskbar/issues/new/choose) · [Зробити форк](https://github.com/Sbirioni/wallpaper-engine-taskbar/fork) · [Написати мені в Discord: **sbirioni**](https://discord.com/users/629764813584728087)

## Ліцензія

[MIT](LICENSE): можна користуватися, змінювати й поширювати, зберігши текст ліцензії. Проєкт не пов’язаний із Wallpaper Engine і Valve. Картинки вище зібрані зі справжнього віджета, шпалери на них узято з Майстерні Steam, вони належать їхнім авторам: [Fujiyama - Japan](https://steamcommunity.com/sharedfiles/filedetails/?id=1913713371), [RED TOKYO](https://steamcommunity.com/sharedfiles/filedetails/?id=1931774782), [Retro Porsche in rain](https://steamcommunity.com/sharedfiles/filedetails/?id=1163613995), [China town](https://steamcommunity.com/sharedfiles/filedetails/?id=1858623984), [Snowy BRZ](https://steamcommunity.com/sharedfiles/filedetails/?id=1903471023).
