// Taskbar widget for Wallpaper Engine: preview, title, previous / pause / next.
// With the Windhawk mod "Fast Wallpaper Switcher" it also uses the picker and the animations of that mod.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Documents;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

static class Text
{
    public static readonly string[] Languages = { "en", "ru", "uk" };
    public static readonly string Language = Pick();

    // English text -> Russian, Ukrainian
    static readonly Dictionary<string, string[]> All = new Dictionary<string, string[]>
    {
        { "Wallpaper Engine is not installed", new[] { "Wallpaper Engine не найден", "Wallpaper Engine не знайдено" } },
        { "Cannot read this file. Fix or delete it:", new[] { "Не удалось прочитать файл. Исправь или удали его:", "Не вдалося прочитати файл. Виправ або видали його:" } },
        { "Cannot save this file:", new[] { "Не удалось сохранить файл:", "Не вдалося зберегти файл:" } },
        { "Choose a wallpaper", new[] { "Выбрать обои", "Вибрати шпалери" } },
        { "Next wallpaper", new[] { "Следующие обои", "Наступні шпалери" } },
        { "Previous wallpaper", new[] { "Предыдущие обои", "Попередні шпалери" } },
        { "Pause", new[] { "Пауза", "Пауза" } },
        { "Resume", new[] { "Продолжить", "Продовжити" } },
        { "Random wallpaper", new[] { "Случайные обои", "Випадкові шпалери" } },
        { "Category", new[] { "Категория", "Категорія" } },
        { "Tag this wallpaper…", new[] { "Разметить эти обои…", "Позначити ці шпалери…" } },
        { "New category…", new[] { "Новая категория…", "Нова категорія…" } },
        { "Category name", new[] { "Название категории", "Назва категорії" } },
        { "Reload wallpaper", new[] { "Перезагрузить обои", "Перезавантажити шпалери" } },
        { "Mute", new[] { "Без звука", "Без звуку" } },
        { "Workshop page", new[] { "Страница в Мастерской", "Сторінка в Майстерні" } },
        { "Wallpaper folder", new[] { "Папка обоев", "Папка шпалер" } },
        { "Open Wallpaper Engine", new[] { "Открыть Wallpaper Engine", "Відкрити Wallpaper Engine" } },
        { "Animation…", new[] { "Анимация…", "Анімація…" } },
        { "No animation", new[] { "Без анимации", "Без анімації" } },
        { "As in the mod", new[] { "Как в моде", "Як у моді" } },
        { "Fade", new[] { "Растворение", "Розчинення" } },
        { "Circle", new[] { "Круг", "Коло" } },
        { "Slide", new[] { "Сдвиг", "Зсув" } },
        { "Zoom", new[] { "Приближение", "Наближення" } },
        { "Ink", new[] { "Чернила", "Чорнило" } },
        { "Slash", new[] { "Разрез", "Розріз" } },
        { "Whip", new[] { "Вращение", "Обертання" } },
        { "Glitch", new[] { "Глитч", "Глітч" } },
        { "Hyperspace", new[] { "Гиперпространство", "Гіперпростір" } },
        { "Burn", new[] { "Огонь", "Вогонь" } },
        { "Freeze", new[] { "Мороз", "Мороз" } },
        { "Dust", new[] { "Пыль", "Пил" } },
        { "Anime", new[] { "Аниме", "Аніме" } },
        { "Breathe", new[] { "Дыхание", "Дихання" } },
        { "Random animation", new[] { "Случайная анимация", "Випадкова анімація" } },
        { "Compact mode", new[] { "Компактный режим", "Компактний режим" } },
        { "Preview on hover", new[] { "Предпросмотр при наведении", "Перегляд при наведенні" } },
        { "Start with Windows", new[] { "Запускать с Windows", "Запускати з Windows" } },
        { "Move left", new[] { "Сдвинуть влево", "Посунути ліворуч" } },
        { "Move right", new[] { "Сдвинуть вправо", "Посунути праворуч" } },
        { "Language…", new[] { "Язык…", "Мова…" } },
        { "Same as Windows", new[] { "Как в Windows", "Як у Windows" } },
        { "Restart widget", new[] { "Перезапустить виджет", "Перезапустити віджет" } },
        { "Close widget", new[] { "Закрыть виджет", "Закрити віджет" } },
        { "All", new[] { "Все", "Усі" } },
        { "No category", new[] { "Без категории", "Без категорії" } },
        { "Any", new[] { "Любые", "Будь-які" } },
        { "Ordinary", new[] { "Обычные", "Звичайні" } },
        { "Suggestive", new[] { "Сексуальные", "Сексуальні" } },
        { "Explicit", new[] { "Откровенные", "Відверті" } },
    };

    static string Pick()
    {
        var saved = Settings.Get("Language", "");
        var language = saved != "" ? saved : CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        return Languages.Contains(language) ? language : "en";
    }

    public static string T(string english)
    {
        string[] other;
        return Language == "en" || !All.TryGetValue(english, out other) ? english : other[Language == "ru" ? 0 : 1];
    }
}

static class Settings
{
    const string Key = @"Software\wallpaper-engine-taskbar";

    static object Read(string name)
    {
        using (var k = Registry.CurrentUser.OpenSubKey(Key)) return k == null ? null : k.GetValue(name);
    }

    public static string Get(string name, string fallback) { return Read(name) as string ?? fallback; }
    public static int Get(string name, int fallback) { return Read(name) as int? ?? fallback; }
    public static bool Get(string name, bool fallback) { return Get(name, fallback ? 1 : 0) != 0; }

    public static void Save(string name, object value)
    {
        using (var k = Registry.CurrentUser.CreateSubKey(Key)) k.SetValue(name, value is bool ? ((bool)value ? 1 : 0) : value);
    }
}

class Wallpaper { public string Id, Title, Type, Project, Preview; }

static class Engine
{
    public static readonly string Dir = FindDir();
    static readonly string Exe = Path.Combine(Dir, "wallpaper64.exe");
    static readonly string Workshop = Path.GetFullPath(Path.Combine(Dir, @"..\..\workshop\content\431960"));
    static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

    static string FindDir()
    {
        using (var hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
        using (var key = hklm.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Steam App 431960"))
        {
            var dir = key == null ? null : key.GetValue("InstallLocation") as string;
            if (dir == null) throw new Exception(Text.T("Wallpaper Engine is not installed"));
            return dir;
        }
    }

    static Dictionary<string, object> ReadJson(string path)
    {
        using (var f = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
        using (var r = new StreamReader(f, Encoding.UTF8))
            return (Dictionary<string, object>)Json.DeserializeObject(r.ReadToEnd());
    }

    static string Str(Dictionary<string, object> d, string key)
    {
        object v;
        return d.TryGetValue(key, out v) ? v as string : null;
    }

    public static List<Wallpaper> List()
    {
        var list = new List<Wallpaper>();
        if (!Directory.Exists(Workshop)) return list;
        foreach (var dir in Directory.GetDirectories(Workshop))
        {
            var project = Path.Combine(dir, "project.json");
            if (!File.Exists(project)) continue;
            try
            {
                var p = ReadJson(project);
                var id = Path.GetFileName(dir);
                list.Add(new Wallpaper
                {
                    Id = id,
                    Title = Str(p, "title") ?? id,
                    Type = (Str(p, "type") ?? "preset").ToLowerInvariant(),
                    Project = project,
                    Preview = dir + "\\" + (Str(p, "preview") ?? "preview.jpg") // may hold characters that Path.Combine refuses
                });
            }
            catch (Exception) { } // one broken wallpaper must not hide the others
        }
        return list.OrderBy(w => w.Title, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    // Workshop id of the wallpaper on the first monitor; null while the config is being rewritten.
    // shortcut: only Monitor0 is read, extend when a second monitor appears.
    public static string CurrentId()
    {
        try
        {
            foreach (var user in ReadJson(Path.Combine(Dir, "config.json")).Values.OfType<Dictionary<string, object>>())
            {
                object o = user;
                foreach (var key in new[] { "general", "wallpaperconfig", "selectedwallpapers", "Monitor0", "file" })
                {
                    var d = o as Dictionary<string, object>;
                    if (d == null || !d.TryGetValue(key, out o)) { o = null; break; }
                }
                if (o is string) return Path.GetFileName(Path.GetDirectoryName((string)o));
            }
        }
        catch (Exception) { }
        return null;
    }

    public static void Control(string args)
    {
        Process.Start(new ProcessStartInfo(Exe, "-control " + args) { UseShellExecute = false }).Dispose();
    }

    static string ModName(string action) { return @"Local\FastWallpaper." + action; }

    // Runs an action of the Windhawk mod; false when the mod is off.
    public static bool Mod(string action)
    {
        EventWaitHandle e;
        if (!EventWaitHandle.TryOpenExisting(ModName(action), out e)) return false;
        using (e) return e.Set();
    }

    public static bool ModHas(string action)
    {
        EventWaitHandle e;
        if (!EventWaitHandle.TryOpenExisting(ModName(action), out e)) return false;
        e.Dispose();
        return true;
    }

    // Animations in the order of the mod's own list; its number 12 is "none".
    public static readonly string[] Animations = { "Fade", "Circle", "Slide", "Zoom", "Ink", "Slash", "Whip", "Glitch", "Hyperspace", "Burn", "Freeze", "Dust", null, "Anime", "Breathe", "Random animation" };
    static MemoryMappedFile request; // stays open, the mod reads it a moment later

    // Opens this wallpaper with an animation. Needs a mod that has the Open action; false without it.
    public static bool ModOpen(Wallpaper w, string animation)
    {
        if (!ModHas("Open")) return false;
        var text = Encoding.Unicode.GetBytes(Array.IndexOf(Animations, animation) + "\n" + w.Project + "\0");
        if (text.Length > 4096) return false;
        if (request == null) request = MemoryMappedFile.CreateOrOpen(ModName("Request"), 4096);
        using (var view = request.CreateViewAccessor()) view.WriteArray(0, text, 0, text.Length);
        return Mod("Open");
    }

    public static void OpenPicker()
    {
        if (!Mod("Picker")) OpenApp();
    }

    public static void OpenApp() { Process.Start(Exe).Dispose(); }

    public static int Step(int index, int delta, int count) { return ((index + delta) % count + count) % count; }
}

// categories.json next to the exe: category name -> workshop ids.
static class Categories
{
    public const string None = "*", Plain = "Ordinary";
    public static readonly string[] Ratings = { Plain, "Suggestive", "Explicit" }; // Plain is not stored: it means "in no other level"
    static readonly string File = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "categories.json");
    static readonly Dictionary<string, List<string>> map = Load();

    static Dictionary<string, List<string>> Load()
    {
        Dictionary<string, List<string>> m = null;
        try
        {
            if (System.IO.File.Exists(File)) m = new JavaScriptSerializer().Deserialize<Dictionary<string, List<string>>>(System.IO.File.ReadAllText(File));
        }
        catch (Exception e) { throw new Exception(Text.T("Cannot read this file. Fix or delete it:") + "\n" + File + "\n\n" + e.Message); }
        m = m ?? new Dictionary<string, List<string>>(); // an empty file
        foreach (var name in m.Keys.Union(Ratings.Skip(1)).ToList()) if (!m.ContainsKey(name) || m[name] == null) m[name] = new List<string>();
        return m;
    }

    public static IEnumerable<string> Names { get { return map.Keys.Where(k => !Ratings.Contains(k)); } }
    public static bool Has(string name, string id) { return map.ContainsKey(name) && map[name].Contains(id); }

    public static void Add(string name)
    {
        if (name == "" || name == None || Ratings.Contains(name) || map.ContainsKey(name)) return;
        map[name] = new List<string>();
        Write();
    }

    public static void Toggle(string name, string id)
    {
        if (!map[name].Remove(id)) map[name].Add(id);
        Write();
    }

    public static string RatingOf(string id) { return Ratings.Skip(1).LastOrDefault(n => Has(n, id)) ?? Plain; }

    public static void Rate(string rating, string id)
    {
        foreach (var name in Ratings.Skip(1)) map[name].Remove(id);
        if (rating != Plain) map[rating].Add(id);
        Write();
    }

    static void Write()
    {
        try
        {
            var temp = File + ".tmp"; // a crash while writing must not lose the list
            System.IO.File.WriteAllText(temp, new JavaScriptSerializer().Serialize(map));
            if (System.IO.File.Exists(File)) System.IO.File.Replace(temp, File, null); else System.IO.File.Move(temp, File);
        }
        catch (Exception e) { MessageBox.Show(Text.T("Cannot save this file:") + "\n" + File + "\n\n" + e.Message, "Wallpaper Engine Taskbar"); }
    }

    // "" = any
    public static bool Match(string id, string category, string rating)
    {
        var inCategory = category == "" || (category == None ? !Names.Any(n => Has(n, id)) : Has(category, id));
        return inCategory && (rating == "" || rating == RatingOf(id));
    }
}

class Widget : Window
{
    static string T(string english) { return Text.T(english); }

    int offset = Settings.Get("Offset", 57); // from the left edge of the bar
    int WidthPx { get { return compact ? 140 : 258; } }

    readonly TextBlock title = new TextBlock { Foreground = Brushes.White, FontSize = 12, FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
    readonly TextBlock kind = new TextBlock { Foreground = Gray(0x98), FontSize = 11, TextTrimming = TextTrimming.CharacterEllipsis };
    readonly Border cover = new Border { Width = 38, Height = 38, CornerRadius = new CornerRadius(4), Background = Gray(0x30) };
    readonly Button pause, open, filter;
    string category = Settings.Get("Category", ""), rating = Settings.Get("Rating", "");
    bool Filtered { get { return category != "" || rating != ""; } }
    readonly StackPanel text = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(9, 0, 4, 0) };
    readonly Popup hover = new Popup { Placement = PlacementMode.Top, AllowsTransparency = true, PopupAnimation = PopupAnimation.Fade, IsHitTestVisible = false };
    readonly DispatcherTimer hoverDelay = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(350) };
    string animation = Settings.Get("Animation", "mod"); // "none", "mod" or a name from Engine.Animations
    bool compact = Settings.Get("Compact", false), preview = Settings.Get("Preview", true);
    readonly DispatcherTimer apply = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
    List<Wallpaper> list = Engine.List();
    int index = -1;
    string seenId;
    bool paused;
    bool muted; // shortcut: Wallpaper Engine does not report this, so it starts as "sound on"
    IntPtr hwnd;
    ContextMenu menu;

    public Widget()
    {
        Title = "Wallpaper Engine Taskbar";
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0)); // alpha 1 keeps the area clickable
        ShowInTaskbar = false;
        ShowActivated = false;
        Topmost = true;
        FontFamily = new FontFamily("Segoe UI");
        UseLayoutRounding = true;
        Width = WidthPx;
        Height = 50;

        text.Children.Add(title);
        text.Children.Add(kind);

        var info = new DockPanel { Background = Brushes.Transparent };
        DockPanel.SetDock(cover, Dock.Left);
        info.Children.Add(cover);
        info.Children.Add(text);
        open = MakeButton(info, T("Choose a wallpaper"), (s, e) => Engine.OpenPicker());

        var root = new DockPanel { Margin = new Thickness(5, 0, 2, 0) };
        var next = MakeButton(Glyph("\uE893"), T("Next wallpaper"), (s, e) => Move(1));
        pause = MakeButton(Glyph("\uE769"), T("Pause"), (s, e) => TogglePause());
        var prev = MakeButton(Glyph("\uE892"), T("Previous wallpaper"), (s, e) => Move(-1));
        filter = MakeButton(Glyph("\uE71C"), T("Category"), (s, e) => OpenCategories());
        foreach (var b in new[] { filter, next, pause, prev })
        {
            b.Width = 22;
            DockPanel.SetDock(b, Dock.Right);
            root.Children.Add(b);
        }
        root.Children.Add(open);
        Content = root;

        hover.PlacementTarget = this;
        hoverDelay.Tick += (s, e) => { hoverDelay.Stop(); if (preview && CursorInside() && (menu == null || !menu.IsOpen)) ShowPreview(); };
        MouseEnter += (s, e) => { if (preview) hoverDelay.Start(); };
        MouseLeave += (s, e) => HidePreview();
        ApplySettings();

        MouseRightButtonUp += (s, e) => { e.Handled = true; OpenMenu(); };

        // Fast clicking only loads the wallpaper you stop on.
        apply.Tick += (s, e) =>
        {
            apply.Stop();
            if (animation == "none" || !Engine.ModOpen(list[index], animation)) Open(list[index]);
            else if (paused) TogglePause();
        };

        SourceInitialized += (s, e) =>
        {
            hwnd = new WindowInteropHelper(this).Handle;
            SetWindowLong(hwnd, GWL_EXSTYLE, GetWindowLong(hwnd, GWL_EXSTYLE) | WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW);
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
            timer.Tick += (s2, e2) => Sync();
            timer.Start();
            Closed += (s2, e2) => timer.Stop();
            Sync();
        };
    }

    static SolidColorBrush Gray(byte v) { return new SolidColorBrush(Color.FromRgb(v, v, v)); }

    static TextBlock Glyph(string g)
    {
        return new TextBlock { Text = g, FontFamily = new FontFamily("Segoe MDL2 Assets"), FontSize = 12, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
    }

    static Button MakeButton(UIElement content, string name, RoutedEventHandler click)
    {
        var frame = new FrameworkElementFactory(typeof(Border));
        frame.SetValue(Border.BackgroundProperty, Brushes.Transparent);
        frame.AppendChild(new FrameworkElementFactory(typeof(ContentPresenter)));
        var b = new Button { Content = content, ToolTip = name, Focusable = false, Cursor = Cursors.Hand, Foreground = Gray(0xC8), Template = new ControlTemplate(typeof(Button)) { VisualTree = frame } };
        AutomationProperties.SetName(b, name);
        b.MouseEnter += (s, e) => b.Foreground = Brushes.White;
        b.MouseLeave += (s, e) => b.Foreground = (Brush)b.Tag ?? Gray(0xC8);
        b.Click += click;
        return b;
    }

    void Move(int delta)
    {
        // The mod animates the change; Sync() then picks up the new title.
        // It cannot step through a category, so there the widget chooses the next one.
        if (!Filtered && animation == "mod" && Engine.Mod(delta > 0 ? "Next" : "Prev"))
        {
            if (paused) TogglePause();
            return;
        }
        list = Engine.List(); // picks up new subscriptions
        var pool = Pool();
        if (pool.Count == 0) return;
        var at = pool.FindIndex(w => w.Id == shownId);
        Show(list.IndexOf(pool[at < 0 ? 0 : Engine.Step(at, delta, pool.Count)]));
        apply.Stop();
        apply.Start();
    }

    string shownId;

    List<Wallpaper> Pool() { return list.Where(w => Categories.Match(w.Id, category, rating)).ToList(); }

    void Choose(string newCategory, string newRating)
    {
        category = newCategory;
        rating = newRating;
        Settings.Save("Category", category);
        Settings.Save("Rating", rating);
        ApplySettings();
        if (shownId != null && !Categories.Match(shownId, category, rating)) Move(1);
    }

    void Open(Wallpaper w)
    {
        Engine.Control("openWallpaper -file \"" + w.Project.Replace('\\', '/') + "\"");
        if (paused) TogglePause();
    }

    void PickRandom()
    {
        if (!Filtered && animation == "mod" && Engine.Mod("Random")) { if (paused) TogglePause(); return; }
        list = Engine.List();
        var pool = Pool();
        pool.RemoveAll(w => w.Id == shownId);
        if (pool.Count == 0) return;
        Show(list.IndexOf(pool[new Random().Next(pool.Count)]));
        apply.Stop();
        apply.Start();
    }

    // Removes the wallpaper and loads it again, for when it froze or glitched.
    void Reload(Wallpaper w)
    {
        Engine.Control("closeWallpaper -monitor 0");
        var wait = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        wait.Tick += (s, e) => { wait.Stop(); Open(w); };
        wait.Start();
    }

    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run", RunName = "wallpaper-engine-taskbar";
    static readonly string Self = System.Reflection.Assembly.GetExecutingAssembly().Location;

    static bool AutoStart
    {
        get { using (var k = Registry.CurrentUser.OpenSubKey(RunKey)) return k != null && (k.GetValue(RunName) as string) == "\"" + Self + "\""; }
        set
        {
            using (var k = Registry.CurrentUser.CreateSubKey(RunKey))
                if (value) k.SetValue(RunName, "\"" + Self + "\""); else k.DeleteValue(RunName, false);
        }
    }

    MenuItem Add(string glyph, string text, bool enabled, Action run)
    {
        var item = new MenuItem { Header = text, Tag = glyph, IsEnabled = enabled };
        item.Click += (s, e) => run();
        menu.Items.Add(item);
        return item;
    }

    void Check(string text, bool on, bool enabled, Action run) { Add(null, text, enabled, run).IsChecked = on; }
    void Line() { menu.Items.Add(new Separator()); }

    void NewMenu()
    {
        HidePreview();
        menu = (ContextMenu)XamlReader.Parse(MenuXaml);
    }

    void PopUp()
    {
        menu.PlacementTarget = this;
        menu.Placement = PlacementMode.Top;
        SetForegroundWindow(hwnd); // otherwise a click elsewhere does not close the menu
        menu.IsOpen = true;
    }

    void OpenMenu()
    {
        var current = list.Find(w => w.Id == shownId);
        NewMenu();
        Add("\uE8B9", T("Choose a wallpaper") + "…", true, Engine.OpenPicker);
        Add("\uE8B1", T("Random wallpaper"), true, PickRandom);
        Add("\uE71C", T("Category") + "…", true, OpenCategories);
        Add("\uE8EC", T("Tag this wallpaper…"), current != null, () => OpenTags(current));
        Line();
        Add(paused ? "\uE768" : "\uE769", paused ? T("Resume") : T("Pause"), true, TogglePause);
        Add("\uE72C", T("Reload wallpaper"), current != null, () => Reload(current));
        Check(T("Mute"), muted, true, () => { muted = !muted; Engine.Control(muted ? "mute" : "unmute"); });
        Line();
        Add("\uE8A7", T("Workshop page"), current != null, () => Process.Start("steam://url/CommunityFilePage/" + current.Id));
        Add("\uE838", T("Wallpaper folder"), current != null, () => Process.Start(Path.GetDirectoryName(current.Project)));
        Add("\uE713", T("Open Wallpaper Engine"), true, Engine.OpenApp);
        Line();
        Add("\uE8B2", T("Animation…"), true, OpenAnimations);
        Check(T("Compact mode"), compact, true, () => { compact = !compact; Settings.Save("Compact", compact); ApplySettings(); });
        Check(T("Preview on hover"), preview, true, () => { preview = !preview; Settings.Save("Preview", preview); ApplySettings(); });
        Check(T("Start with Windows"), AutoStart, true, () => AutoStart = !AutoStart);
        Add("\uE76B", T("Move left"), true, () => Shift(-20)).StaysOpenOnClick = true;
        Add("\uE76C", T("Move right"), true, () => Shift(20)).StaysOpenOnClick = true;
        Add("\uE774", T("Language…"), true, OpenLanguages);
        Add("\uE777", T("Restart widget"), true, Restart);
        Add("\uE711", T("Close widget"), true, Close);
        PopUp();
    }

    int Fit(int x) { return Math.Max(0, Math.Min((int)SystemParameters.PrimaryScreenWidth - WidthPx, x)); }

    void Shift(int by)
    {
        offset = Fit(Fit(offset) + by);
        Settings.Save("Offset", offset);
        Sync();
    }

    void Restart() { Process.Start(Self, "--restart"); Close(); }

    void OpenAnimations()
    {
        NewMenu();
        Action<string, string, bool> pick = (text, name, enabled) => Check(T(text), animation == name, enabled, () => { animation = name; Settings.Save("Animation", name); });
        pick("No animation", "none", true);
        pick("As in the mod", "mod", Engine.ModHas("Next"));
        if (Engine.ModHas("Open"))
        {
            Line();
            foreach (var name in Engine.Animations) if (name != null) pick(name, name, true);
        }
        PopUp();
    }

    void OpenLanguages()
    {
        NewMenu();
        var saved = Settings.Get("Language", "");
        Action<string, string> pick = (text, language) => Check(text, saved == language, true, () => { Settings.Save("Language", language); Restart(); });
        pick(T("Same as Windows"), "");
        foreach (var language in Text.Languages) pick(new CultureInfo(language).NativeName, language);
        PopUp();
    }

    void OpenCategories()
    {
        list = Engine.List();
        NewMenu();
        Action<string, string> pick = (text, name) =>
        {
            var count = list.Count(w => Categories.Match(w.Id, name, rating));
            if (name == Categories.None && count == 0) return;
            Check(text + "  ·  " + count, category == name, count > 0, () => Choose(name, rating));
        };
        pick(T("All"), "");
        foreach (var name in Categories.Names) pick(name, name);
        pick(T("No category"), Categories.None);
        Line();
        Action<string, string> rate = (text, value) =>
        {
            var count = list.Count(w => Categories.Match(w.Id, category, value));
            Check(text + "  ·  " + count, rating == value, count > 0, () => Choose(category, value));
        };
        rate(T("Any"), "");
        foreach (var level in Categories.Ratings) rate(T(level), level);
        PopUp();
    }

    void OpenTags(Wallpaper w)
    {
        NewMenu();
        foreach (var name in Categories.Names.ToList())
        {
            var tag = name;
            var item = Add(null, name, true, () => Categories.Toggle(tag, w.Id));
            item.IsCheckable = true;
            item.StaysOpenOnClick = true;
            item.IsChecked = Categories.Has(name, w.Id);
        }
        Add("\uE710", T("New category…"), true, () =>
        {
            Categories.Add(Microsoft.VisualBasic.Interaction.InputBox(T("Category name"), Title).Trim());
            OpenTags(w);
        });
        Line();
        foreach (var name in Categories.Ratings)
        {
            var level = name;
            Check(T(name), Categories.RatingOf(w.Id) == name, true, () => Categories.Rate(level, w.Id));
        }
        PopUp();
    }

    const string MenuXaml = @"
<ContextMenu xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
             FontFamily='Segoe UI' FontSize='12' Foreground='#E8E8E8' HasDropShadow='True'>
  <ContextMenu.Resources>
    <Style TargetType='MenuItem'>
      <Setter Property='Foreground' Value='#E8E8E8'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='MenuItem'>
            <Border x:Name='row' Background='Transparent' CornerRadius='4' Height='29' Margin='4,0'>
              <Grid>
                <Grid.ColumnDefinitions><ColumnDefinition Width='30'/><ColumnDefinition/></Grid.ColumnDefinitions>
                <TextBlock x:Name='icon' Text='{TemplateBinding Tag}' FontFamily='Segoe MDL2 Assets' FontSize='12' Foreground='#9A9A9A' HorizontalAlignment='Center' VerticalAlignment='Center'/>
                <Ellipse x:Name='dot' Width='6' Height='6' Fill='#0A84FF' Visibility='Collapsed'/>
                <ContentPresenter Grid.Column='1' ContentSource='Header' VerticalAlignment='Center' Margin='0,0,18,1'/>
              </Grid>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property='IsChecked' Value='True'><Setter TargetName='dot' Property='Visibility' Value='Visible'/></Trigger>
              <Trigger Property='IsHighlighted' Value='True'>
                <Setter TargetName='row' Property='Background' Value='#2E2E32'/>
                <Setter TargetName='icon' Property='Foreground' Value='White'/>
              </Trigger>
              <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.4'/></Trigger>
            </ControlTemplate.Triggers>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>
    <Style x:Key='{x:Static MenuItem.SeparatorStyleKey}' TargetType='Separator'>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='Separator'><Border Height='1' Background='#333337' Margin='12,4'/></ControlTemplate>
        </Setter.Value>
      </Setter>
    </Style>
  </ContextMenu.Resources>
  <ContextMenu.Template>
    <ControlTemplate TargetType='ContextMenu'>
      <Border Background='#1A1A1C' BorderBrush='#3A3A3E' BorderThickness='1' CornerRadius='8' Padding='0,5' MinWidth='222'>
        <ItemsPresenter KeyboardNavigation.DirectionalNavigation='Cycle'/>
      </Border>
    </ControlTemplate>
  </ContextMenu.Template>
</ContextMenu>";

    void Show(int i)
    {
        index = i;
        var w = list[i];
        shownId = w.Id;
        title.Text = w.Title;
        kind.Text = w.Type;
        cover.Background = LoadPreview(w.Preview, 76);
        if (hover.IsOpen) ShowPreview();
    }

    void ShowPreview()
    {
        var w = list.Find(x => x.Id == shownId);
        var image = w == null ? null : LoadPreview(w.Preview, 0) as ImageBrush;
        if (image == null) { hover.IsOpen = false; return; }
        var source = (BitmapSource)image.ImageSource;
        var box = new StackPanel();
        box.Children.Add(new Border { Width = 240, Height = Math.Min(240, 240.0 * source.PixelHeight / source.PixelWidth), CornerRadius = new CornerRadius(6), Background = image });
        box.Children.Add(new TextBlock { Text = w.Title, Foreground = Brushes.White, FontSize = 12, FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 232, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(4, 7, 4, 0) });
        box.Children.Add(new TextBlock { Text = w.Type, Foreground = Gray(0x98), FontSize = 11, Margin = new Thickness(4, 0, 4, 2) });
        hover.Child = new Border { Background = Gray(0x1A), BorderBrush = Gray(0x3A), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(6), Margin = new Thickness(0, 0, 0, 4), Child = box };
        TextElement.SetFontFamily(hover.Child, FontFamily);
        hover.IsOpen = true;
    }

    void HidePreview() { hoverDelay.Stop(); hover.IsOpen = false; }

    void ApplySettings()
    {
        text.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
        Width = WidthPx;
        HidePreview();
        if (category != "" && category != Categories.None && !Categories.Names.Contains(category)) category = "";
        if (!Categories.Ratings.Contains(rating)) rating = "";
        filter.Tag = filter.Foreground = Filtered ? new SolidColorBrush(Color.FromRgb(0x0A, 0x84, 0xFF)) : Gray(0xC8);
        filter.ToolTip = T("Category") + ": " + (category == "" ? T("All") : category == Categories.None ? T("No category") : category) + (rating == "" ? "" : ", " + T(rating));
        open.ToolTip = preview ? null : T("Choose a wallpaper"); // the tooltip would cover the preview
        if (hwnd != IntPtr.Zero) Sync();
    }

    // height 0 keeps the original size
    static Brush LoadPreview(string path, int height)
    {
        try
        {
            using (var file = System.Drawing.Image.FromFile(path))
            using (var png = new MemoryStream())
            {
                // Animated previews often start with a black frame, so take the middle one.
                if (file.RawFormat.Equals(ImageFormat.Gif))
                    file.SelectActiveFrame(FrameDimension.Time, file.GetFrameCount(FrameDimension.Time) / 2);
                file.Save(png, ImageFormat.Png);
                png.Position = 0;
                var img = new BitmapImage();
                img.BeginInit();
                img.CacheOption = BitmapCacheOption.OnLoad;
                img.DecodePixelHeight = height;
                img.StreamSource = png;
                img.EndInit();
                return new ImageBrush(img) { Stretch = Stretch.UniformToFill };
            }
        }
        catch (Exception) { return Gray(0x30); }
    }

    void TogglePause()
    {
        paused = !paused;
        Engine.Control(paused ? "pause" : "play");
        ((TextBlock)pause.Content).Text = paused ? "\uE768" : "\uE769";
        pause.ToolTip = paused ? T("Resume") : T("Pause");
        AutomationProperties.SetName(pause, (string)pause.ToolTip);
    }

    void Sync()
    {
        // React only to a change, so a click is not undone before the config is rewritten.
        var id = Engine.CurrentId();
        if (id != null && id != seenId)
        {
            seenId = id;
            var i = list.FindIndex(w => w.Id == id);
            if (i < 0) { list = Engine.List(); i = list.FindIndex(w => w.Id == id); }
            if (i >= 0) Show(i);
            else { shownId = id; title.Text = id; kind.Text = "wallpaper engine"; cover.Background = Gray(0x30); }
        }

        if (hover.IsOpen && !CursorInside()) HidePreview(); // a fast move can skip MouseLeave

        var bar = FindWindow("topbar", null);
        if (bar == IntPtr.Zero)
        {
            bar = FindWindow("Shell_TrayWnd", null);
            if (bar != IntPtr.Zero) AttachTo(bar);
        }
        RECT r;
        var show = bar != IntPtr.Zero && IsWindowVisible(bar) && GetWindowRect(bar, out r) && !FullScreenApp();
        if (!show) { HidePreview(); ShowWindow(hwnd, SW_HIDE); return; }
        GetWindowRect(bar, out r);
        var scale = PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice.M11;
        uint flags = SWP_NOACTIVATE | SWP_SHOWWINDOW;
        if (!IsAbove(bar)) flags |= SWP_NOZORDER;
        SetWindowPos(hwnd, HWND_TOPMOST, r.Left + (int)(Fit(offset) * scale), r.Top, (int)(WidthPx * scale), r.Bottom - r.Top, flags);
    }

    bool CursorInside()
    {
        POINT p;
        RECT r;
        return GetCursorPos(out p) && GetWindowRect(hwnd, out r) && p.X >= r.Left && p.X < r.Right && p.Y >= r.Top && p.Y < r.Bottom;
    }

    // Windows lifts its bar over every other window on a click and while Start is open.
    // Only windows owned by the bar stay above it, so the Spotify widget of WinRust gets the same owner.
    void AttachTo(IntPtr bar)
    {
        RECT b, r;
        GetWindowRect(bar, out b);
        Own(hwnd, bar);
        for (var h = FindWindowEx(IntPtr.Zero, IntPtr.Zero, "ViewBarSpotify", null); h != IntPtr.Zero; h = FindWindowEx(IntPtr.Zero, h, "ViewBarSpotify", null))
            if (IsWindowVisible(h) && GetWindowRect(h, out r) && r.Top >= b.Top) Own(h, bar); // not its pop-ups
    }

    static void Own(IntPtr window, IntPtr owner)
    {
        if (GetWindow(window, GW_OWNER) != owner) SetWindowLongPtr(window, GWLP_HWNDPARENT, owner);
    }

    bool IsAbove(IntPtr other)
    {
        for (var h = GetWindow(hwnd, GW_HWNDPREV); h != IntPtr.Zero; h = GetWindow(h, GW_HWNDPREV))
            if (h == other) return true;
        return false;
    }

    // The desktop, Start, search and task view can cover the whole screen, but the bar stays visible with them.
    static readonly string[] ShellWindows = { "Progman", "WorkerW", "Windows.UI.Core.CoreWindow", "XamlExplorerHostIslandWindow" };

    static bool FullScreenApp()
    {
        var h = GetForegroundWindow();
        var cls = new StringBuilder(64);
        GetClassName(h, cls, 64);
        if (h == IntPtr.Zero || ShellWindows.Contains(cls.ToString())) return false;
        RECT r;
        GetWindowRect(h, out r);
        return r.Left <= 0 && r.Top <= 0 && r.Right >= GetSystemMetrics(0) && r.Bottom >= GetSystemMetrics(1);
    }

    [STAThread]
    static int Main(string[] args)
    {
        if (args.Contains("--check")) try { return Check(); } catch (Exception) { return 6; }
        using (var one = new Mutex(false, @"Local\wallpaper-engine-taskbar"))
        {
            try { if (!one.WaitOne(args.Contains("--restart") ? 5000 : 0)) return 0; }
            catch (AbandonedMutexException) { } // the previous widget was killed; the lock is ours
            try { new Application().Run(new Widget()); return 0; }
            catch (Exception e) { MessageBox.Show(e.GetBaseException().Message, "Wallpaper Engine Taskbar"); return 1; }
        }
    }

    static int Check()
    {
        var all = Engine.List();
        if (Engine.Step(0, -1, 3) != 2 || Engine.Step(2, 1, 3) != 0 || Engine.Step(1, 1, 3) != 2) return 1;
        if (all.Count == 0) return 2;
        if (Engine.CurrentId() == null) return 3;
        // every wallpaper has exactly one level, and "no category" is exactly what the categories miss
        if (Categories.Ratings.Sum(n => all.Count(w => Categories.Match(w.Id, "", n))) != all.Count) return 4;
        if (all.Count(w => Categories.Match(w.Id, Categories.None, "")) != all.Count(w => !Categories.Names.Any(n => Categories.Match(w.Id, n, "")))) return 5;
        return 0;
    }

    const int GWLP_HWNDPARENT = -8, GWL_EXSTYLE = -20, WS_EX_NOACTIVATE = 0x08000000, WS_EX_TOOLWINDOW = 0x80, SW_HIDE = 0;
    const uint SWP_NOZORDER = 4, SWP_NOACTIVATE = 0x10, SWP_SHOWWINDOW = 0x40, GW_HWNDPREV = 3, GW_OWNER = 4;
    static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    [StructLayout(LayoutKind.Sequential)] struct RECT { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)] struct POINT { public int X, Y; }
    [DllImport("user32.dll")] static extern IntPtr SetWindowLongPtr(IntPtr h, int i, IntPtr v);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string cls, string name);
    [DllImport("user32.dll")] static extern bool GetCursorPos(out POINT p);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string cls, string name);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int cmd);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int t, uint flags);
    [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h, uint cmd);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] static extern int GetSystemMetrics(int i);
}
