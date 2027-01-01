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
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

static class Text
{
    // Every language below keeps the order of this list.
    static readonly string[] English =
    {
        "Wallpaper Engine is not installed", "Cannot read this file. Fix or delete it:", "Cannot save this file:",
        "Choose a wallpaper", "Next wallpaper", "Previous wallpaper", "Pause", "Resume", "Random wallpaper", "Category",
        "Tag this wallpaper…", "New category…", "Category name", "Reload wallpaper", "Mute", "Workshop page", "Wallpaper folder",
        "Open Wallpaper Engine", "Animation…", "No animation", "As in the mod",
        "Fade", "Circle", "Slide", "Zoom", "Ink", "Slash", "Whip",
        "Glitch", "Hyperspace", "Burn", "Freeze", "Dust", "Anime", "Breathe", "Random animation",
        "Compact mode", "Preview on hover", "Start with Windows", "Move left", "Move right",
        "Language…", "Same as Windows", "Restart widget", "Close widget",
        "All", "No category", "Any", "Ordinary", "Suggestive", "Explicit"
    };

    static readonly Dictionary<string, string[]> All = new Dictionary<string, string[]>
    {
        { "de", new[] {
            "Wallpaper Engine ist nicht installiert", "Diese Datei kann nicht gelesen werden. Korrigiere oder lösche sie:", "Diese Datei kann nicht gespeichert werden:",
            "Hintergrund auswählen", "Nächster Hintergrund", "Vorheriger Hintergrund", "Pause", "Fortsetzen", "Zufälliger Hintergrund", "Kategorie",
            "Hintergrund einordnen…", "Neue Kategorie…", "Name der Kategorie", "Hintergrund neu laden", "Stumm schalten", "Workshop-Seite", "Ordner des Hintergrunds",
            "Wallpaper Engine öffnen", "Animation…", "Keine Animation", "Wie im Mod",
            "Überblenden", "Kreis", "Schieben", "Zoom", "Tinte", "Schnitt", "Wirbel",
            "Glitch", "Hyperraum", "Verbrennen", "Vereisen", "Staub", "Anime", "Atmen", "Zufällige Animation",
            "Kompakter Modus", "Vorschau beim Daraufzeigen", "Mit Windows starten", "Nach links verschieben", "Nach rechts verschieben",
            "Sprache…", "Wie Windows", "Widget neu starten", "Widget schließen",
            "Alle", "Ohne Kategorie", "Beliebig", "Normal", "Freizügig", "Explizit" } },
        { "es", new[] {
            "Wallpaper Engine no está instalado", "No se puede leer este archivo. Corrígelo o elimínalo:", "No se puede guardar este archivo:",
            "Elegir fondo", "Fondo siguiente", "Fondo anterior", "Pausar", "Reanudar", "Fondo aleatorio", "Categoría",
            "Etiquetar este fondo…", "Nueva categoría…", "Nombre de la categoría", "Recargar fondo", "Silenciar", "Página de Workshop", "Carpeta del fondo",
            "Abrir Wallpaper Engine", "Animación…", "Sin animación", "Como en el mod",
            "Fundido", "Círculo", "Deslizamiento", "Zoom", "Tinta", "Corte", "Giro",
            "Glitch", "Hiperespacio", "Fuego", "Hielo", "Polvo", "Anime", "Respiración", "Animación aleatoria",
            "Modo compacto", "Vista previa al pasar el cursor", "Iniciar con Windows", "Mover a la izquierda", "Mover a la derecha",
            "Idioma…", "Igual que Windows", "Reiniciar widget", "Cerrar widget",
            "Todos", "Sin categoría", "Cualquiera", "Normales", "Sugerentes", "Explícitos" } },
        { "fr", new[] {
            "Wallpaper Engine n'est pas installé", "Impossible de lire ce fichier. Corrige-le ou supprime-le :", "Impossible d'enregistrer ce fichier :",
            "Choisir un fond d'écran", "Fond d'écran suivant", "Fond d'écran précédent", "Pause", "Reprendre", "Fond d'écran aléatoire", "Catégorie",
            "Classer ce fond d'écran…", "Nouvelle catégorie…", "Nom de la catégorie", "Recharger le fond d'écran", "Couper le son", "Page du Workshop", "Dossier du fond d'écran",
            "Ouvrir Wallpaper Engine", "Animation…", "Aucune animation", "Comme dans le mod",
            "Fondu", "Cercle", "Glissement", "Zoom", "Encre", "Entaille", "Tourbillon",
            "Glitch", "Hyperespace", "Combustion", "Givre", "Poussière", "Anime", "Respiration", "Animation aléatoire",
            "Mode compact", "Aperçu au survol", "Lancer au démarrage de Windows", "Déplacer vers la gauche", "Déplacer vers la droite",
            "Langue…", "Comme Windows", "Redémarrer le widget", "Fermer le widget",
            "Tous", "Sans catégorie", "Peu importe", "Tout public", "Suggestifs", "Explicites" } },
        { "it", new[] {
            "Wallpaper Engine non è installato", "Impossibile leggere questo file. Correggilo o eliminalo:", "Impossibile salvare questo file:",
            "Scegli uno sfondo", "Sfondo successivo", "Sfondo precedente", "Pausa", "Riprendi", "Sfondo casuale", "Categoria",
            "Classifica questo sfondo…", "Nuova categoria…", "Nome della categoria", "Ricarica sfondo", "Disattiva audio", "Pagina del Workshop", "Cartella dello sfondo",
            "Apri Wallpaper Engine", "Animazione…", "Nessuna animazione", "Come nella mod",
            "Dissolvenza", "Cerchio", "Scorrimento", "Zoom", "Inchiostro", "Taglio", "Rotazione",
            "Glitch", "Iperspazio", "Fuoco", "Ghiaccio", "Polvere", "Anime", "Respiro", "Animazione casuale",
            "Modalità compatta", "Anteprima al passaggio del mouse", "Avvia con Windows", "Sposta a sinistra", "Sposta a destra",
            "Lingua…", "Come Windows", "Riavvia widget", "Chiudi widget",
            "Tutti", "Senza categoria", "Qualsiasi", "Normali", "Provocanti", "Espliciti" } },
        { "pl", new[] {
            "Wallpaper Engine nie jest zainstalowany", "Nie można odczytać tego pliku. Napraw go lub usuń:", "Nie można zapisać tego pliku:",
            "Wybierz tapetę", "Następna tapeta", "Poprzednia tapeta", "Wstrzymaj", "Wznów", "Losowa tapeta", "Kategoria",
            "Oznacz tę tapetę…", "Nowa kategoria…", "Nazwa kategorii", "Załaduj tapetę ponownie", "Wycisz", "Strona w Warsztacie", "Folder tapety",
            "Otwórz Wallpaper Engine", "Animacja…", "Bez animacji", "Jak w modyfikacji",
            "Przenikanie", "Okrąg", "Przesunięcie", "Przybliżenie", "Atrament", "Cięcie", "Wirowanie",
            "Glitch", "Hiperprzestrzeń", "Spalanie", "Zamarzanie", "Pył", "Anime", "Oddech", "Losowa animacja",
            "Tryb kompaktowy", "Podgląd po najechaniu", "Uruchamiaj z systemem Windows", "Przesuń w lewo", "Przesuń w prawo",
            "Język…", "Jak w systemie Windows", "Uruchom widżet ponownie", "Zamknij widżet",
            "Wszystkie", "Bez kategorii", "Dowolne", "Zwykłe", "Zmysłowe", "Dla dorosłych" } },
        { "pt", new[] {
            "O Wallpaper Engine não está instalado", "Não é possível ler este arquivo. Corrija ou exclua:", "Não é possível salvar este arquivo:",
            "Escolher papel de parede", "Próximo papel de parede", "Papel de parede anterior", "Pausar", "Retomar", "Papel de parede aleatório", "Categoria",
            "Classificar este papel de parede…", "Nova categoria…", "Nome da categoria", "Recarregar papel de parede", "Silenciar", "Página da Oficina", "Pasta do papel de parede",
            "Abrir o Wallpaper Engine", "Animação…", "Sem animação", "Como no mod",
            "Esmaecer", "Círculo", "Deslizar", "Zoom", "Tinta", "Corte", "Giro",
            "Glitch", "Hiperespaço", "Fogo", "Gelo", "Poeira", "Anime", "Respiração", "Animação aleatória",
            "Modo compacto", "Prévia ao passar o mouse", "Iniciar com o Windows", "Mover para a esquerda", "Mover para a direita",
            "Idioma…", "Igual ao Windows", "Reiniciar widget", "Fechar widget",
            "Todos", "Sem categoria", "Qualquer um", "Comuns", "Sugestivos", "Explícitos" } },
        { "tr", new[] {
            "Wallpaper Engine yüklü değil", "Bu dosya okunamıyor. Düzelt veya sil:", "Bu dosya kaydedilemiyor:",
            "Duvar kağıdı seç", "Sonraki duvar kağıdı", "Önceki duvar kağıdı", "Duraklat", "Devam et", "Rastgele duvar kağıdı", "Kategori",
            "Bu duvar kağıdını etiketle…", "Yeni kategori…", "Kategori adı", "Duvar kağıdını yeniden yükle", "Sesi kapat", "Atölye sayfası", "Duvar kağıdı klasörü",
            "Wallpaper Engine'i aç", "Animasyon…", "Animasyon yok", "Moddaki gibi",
            "Solma", "Daire", "Kayma", "Yakınlaştırma", "Mürekkep", "Kesik", "Dönüş",
            "Glitch", "Hiperuzay", "Yanma", "Donma", "Toz", "Anime", "Nefes", "Rastgele animasyon",
            "Kompakt mod", "Üzerine gelince önizleme", "Windows ile başlat", "Sola taşı", "Sağa taşı",
            "Dil…", "Windows ile aynı", "Widget'ı yeniden başlat", "Widget'ı kapat",
            "Tümü", "Kategorisiz", "Herhangi biri", "Normal", "Cinsel imalı", "Müstehcen" } },
        { "cs", new[] {
            "Wallpaper Engine není nainstalován", "Tento soubor nelze přečíst. Oprav ho nebo odstraň:", "Tento soubor nelze uložit:",
            "Vybrat pozadí", "Další pozadí", "Předchozí pozadí", "Pozastavit", "Pokračovat", "Náhodné pozadí", "Kategorie",
            "Zařadit toto pozadí…", "Nová kategorie…", "Název kategorie", "Znovu načíst pozadí", "Ztlumit", "Stránka ve Workshopu", "Složka pozadí",
            "Otevřít Wallpaper Engine", "Animace…", "Bez animace", "Jako v modu",
            "Prolnutí", "Kruh", "Posunutí", "Přiblížení", "Inkoust", "Seknutí", "Roztočení",
            "Glitch", "Hyperprostor", "Spálení", "Zamrznutí", "Prach", "Anime", "Dýchání", "Náhodná animace",
            "Kompaktní režim", "Náhled při najetí myší", "Spouštět s Windows", "Posunout doleva", "Posunout doprava",
            "Jazyk…", "Podle Windows", "Restartovat widget", "Zavřít widget",
            "Všechna", "Bez kategorie", "Libovolná", "Běžná", "Smyslná", "Explicitní" } },
        { "ru", new[] {
            "Wallpaper Engine не найден", "Не удалось прочитать файл. Исправь или удали его:", "Не удалось сохранить файл:",
            "Выбрать обои", "Следующие обои", "Предыдущие обои", "Пауза", "Продолжить", "Случайные обои", "Категория",
            "Разметить эти обои…", "Новая категория…", "Название категории", "Перезагрузить обои", "Без звука", "Страница в Мастерской", "Папка обоев",
            "Открыть Wallpaper Engine", "Анимация…", "Без анимации", "Как в моде",
            "Растворение", "Круг", "Сдвиг", "Приближение", "Чернила", "Разрез", "Вращение",
            "Глитч", "Гиперпространство", "Огонь", "Мороз", "Пыль", "Аниме", "Дыхание", "Случайная анимация",
            "Компактный режим", "Предпросмотр при наведении", "Запускать с Windows", "Сдвинуть влево", "Сдвинуть вправо",
            "Язык…", "Как в Windows", "Перезапустить виджет", "Закрыть виджет",
            "Все", "Без категории", "Любые", "Обычные", "Сексуальные", "Откровенные" } },
        { "uk", new[] {
            "Wallpaper Engine не знайдено", "Не вдалося прочитати файл. Виправ або видали його:", "Не вдалося зберегти файл:",
            "Вибрати шпалери", "Наступні шпалери", "Попередні шпалери", "Пауза", "Продовжити", "Випадкові шпалери", "Категорія",
            "Позначити ці шпалери…", "Нова категорія…", "Назва категорії", "Перезавантажити шпалери", "Без звуку", "Сторінка в Майстерні", "Папка шпалер",
            "Відкрити Wallpaper Engine", "Анімація…", "Без анімації", "Як у моді",
            "Розчинення", "Коло", "Зсув", "Наближення", "Чорнило", "Розріз", "Обертання",
            "Глітч", "Гіперпростір", "Вогонь", "Мороз", "Пил", "Аніме", "Дихання", "Випадкова анімація",
            "Компактний режим", "Перегляд при наведенні", "Запускати з Windows", "Посунути ліворуч", "Посунути праворуч",
            "Мова…", "Як у Windows", "Перезапустити віджет", "Закрити віджет",
            "Усі", "Без категорії", "Будь-які", "Звичайні", "Сексуальні", "Відверті" } },
        { "zh-Hans", new[] {
            "未安装 Wallpaper Engine", "无法读取此文件，请修复或删除：", "无法保存此文件：",
            "选择壁纸", "下一张壁纸", "上一张壁纸", "暂停", "继续", "随机壁纸", "类别",
            "为此壁纸分类…", "新建类别…", "类别名称", "重新加载壁纸", "静音", "创意工坊页面", "壁纸文件夹",
            "打开 Wallpaper Engine", "动画…", "无动画", "与模组一致",
            "淡入淡出", "圆形", "滑动", "缩放", "水墨", "斩击", "旋转",
            "故障", "超空间", "燃烧", "冰冻", "尘埃", "动漫", "呼吸", "随机动画",
            "紧凑模式", "悬停时预览", "开机时启动", "左移", "右移",
            "语言…", "与 Windows 相同", "重启小组件", "关闭小组件",
            "全部", "无类别", "不限", "普通", "性暗示", "露骨" } },
        { "zh-Hant", new[] {
            "未安裝 Wallpaper Engine", "無法讀取此檔案，請修復或刪除：", "無法儲存此檔案：",
            "選擇桌布", "下一張桌布", "上一張桌布", "暫停", "繼續", "隨機桌布", "類別",
            "為此桌布分類…", "新增類別…", "類別名稱", "重新載入桌布", "靜音", "工作坊頁面", "桌布資料夾",
            "開啟 Wallpaper Engine", "動畫…", "無動畫", "與模組相同",
            "淡入淡出", "圓形", "滑動", "縮放", "水墨", "斬擊", "旋轉",
            "故障", "超空間", "燃燒", "冰凍", "塵埃", "動漫", "呼吸", "隨機動畫",
            "精簡模式", "滑鼠停留時預覽", "開機時啟動", "向左移", "向右移",
            "語言…", "與 Windows 相同", "重新啟動小工具", "關閉小工具",
            "全部", "無類別", "不限", "一般", "性暗示", "露骨" } },
        { "ja", new[] {
            "Wallpaper Engine がインストールされていません", "このファイルを読み取れません。修正するか削除してください：", "このファイルを保存できません：",
            "壁紙を選択", "次の壁紙", "前の壁紙", "一時停止", "再開", "ランダムな壁紙", "カテゴリ",
            "この壁紙を分類…", "新しいカテゴリ…", "カテゴリ名", "壁紙を再読み込み", "ミュート", "ワークショップページ", "壁紙のフォルダー",
            "Wallpaper Engine を開く", "アニメーション…", "アニメーションなし", "MOD の設定に従う",
            "フェード", "サークル", "スライド", "ズーム", "インク", "斬撃", "スピン",
            "グリッチ", "ハイパースペース", "燃焼", "凍結", "ダスト", "アニメ", "呼吸", "ランダムなアニメーション",
            "コンパクトモード", "ホバー時にプレビュー", "Windows と同時に起動", "左へ移動", "右へ移動",
            "言語…", "Windows と同じ", "ウィジェットを再起動", "ウィジェットを閉じる",
            "すべて", "カテゴリなし", "指定なし", "一般", "性的示唆", "露骨な性的表現" } },
        { "ko", new[] {
            "Wallpaper Engine이 설치되어 있지 않습니다", "이 파일을 읽을 수 없습니다. 수정하거나 삭제하세요:", "이 파일을 저장할 수 없습니다:",
            "배경화면 선택", "다음 배경화면", "이전 배경화면", "일시정지", "재개", "무작위 배경화면", "카테고리",
            "이 배경화면 분류…", "새 카테고리…", "카테고리 이름", "배경화면 다시 로드", "음소거", "창작마당 페이지", "배경화면 폴더",
            "Wallpaper Engine 열기", "애니메이션…", "애니메이션 없음", "모드 설정과 동일",
            "페이드", "원", "슬라이드", "확대", "잉크", "베기", "회전",
            "글리치", "하이퍼스페이스", "불태우기", "얼리기", "먼지", "아니메", "숨쉬기", "무작위 애니메이션",
            "컴팩트 모드", "마우스를 올리면 미리 보기", "Windows 시작 시 실행", "왼쪽으로 이동", "오른쪽으로 이동",
            "언어…", "Windows와 동일", "위젯 다시 시작", "위젯 닫기",
            "모두", "카테고리 없음", "상관없음", "일반", "선정적", "노골적" } }
    };

    public static readonly string[] Languages = new[] { "en" }.Concat(All.Keys).ToArray();
    public static readonly string Language = Pick();
    public static bool Complete { get { return All.Values.All(texts => texts.Length == English.Length); } }

    static string Pick()
    {
        var saved = Settings.Get("Language", "");
        return Languages.Contains(saved) ? saved : Closest(CultureInfo.CurrentUICulture);
    }

    // zh-TW -> zh-Hant, pt-BR -> pt; English when there is no translation
    static string Closest(CultureInfo culture)
    {
        for (; culture.Name != ""; culture = culture.Parent)
            if (Languages.Contains(culture.Name)) return culture.Name;
        return "en";
    }

    public static string T(string english)
    {
        var i = Language == "en" ? -1 : Array.IndexOf(English, english);
        return i < 0 ? english : All[Language][i];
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

// The built-in animations. A picture of the desktop covers it while the wallpaper changes underneath,
// then turns into a picture of the new one and goes away. It lies under all other windows.
class Cover : Window
{
    public static readonly string[] Kinds = { "Fade", "Circle", "Slide", "Zoom", "Ink", "Slash", "Whip", "Glitch", "Hyperspace", "Burn", "Freeze", "Dust", "Anime", "Breathe" };
    static readonly Random random = new Random();
    static Cover current;
    public static bool Active { get { return current != null; } }

    readonly Image before = new Image { Stretch = Stretch.Fill }, after = new Image { Stretch = Stretch.Fill };
    readonly DispatcherTimer poll = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(40) };

    // Any other kind means a random one, except "mod": the mod cannot open a given wallpaper, so it gets a fade.
    public static void Play(string kind, Action open, Func<bool> changed)
    {
        if (current != null) current.Close();
        var desktop = Desktop();
        var old = desktop == IntPtr.Zero ? null : Shot(desktop);
        if (old == null) { open(); return; }
        if (!Kinds.Contains(kind)) kind = kind == "mod" ? "Fade" : Kinds[random.Next(Kinds.Length)];
        current = new Cover(kind, desktop, old, open, changed);
        current.Show();
    }

    Cover(string kind, IntPtr desktop, BitmapSource old, Action open, Func<bool> changed)
    {
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        ShowInTaskbar = false;
        ShowActivated = false;
        Focusable = false;
        Background = Brushes.Black;
        Left = Top = -32000; // off the screen until the picture is drawn
        before.Source = old;
        var grid = new Grid { ClipToBounds = true };
        grid.Children.Add(before);
        Content = grid;

        var area = Area(desktop);
        SourceInitialized += (s, e) =>
        {
            var h = new WindowInteropHelper(this).Handle;
            SetWindowLong(h, -20, GetWindowLong(h, -20) | 0x08000080); // no focus, not in Alt+Tab
            SetProp(h, "NonRudeHWND", new IntPtr(1)); // the taskbar must not take it for a full-screen program
            SetWindowPos(h, new IntPtr(1), -32000, -32000, area.Width, area.Height, 0x10);
        };
        Closed += (s, e) => { poll.Stop(); if (current == this) current = null; };

        var clock = new Stopwatch();
        var last = Sample(old);
        long changedAt = -1;
        ContentRendered += (s, e) =>
        {
            // Right above the desktop: "Show desktop" lifts it over other windows, so the bottom is not enough.
            SetWindowPos(new WindowInteropHelper(this).Handle, GetWindow(desktop, 3), area.X, area.Y, area.Width, area.Height, 0x10);
            open();
            if (Blend.Has(kind) && Blend.Shader(kind) == null) kind = "Fade";
            clock.Start();
            poll.Start();
        };
        poll.Tick += (s, e) =>
        {
            // The new wallpaper shows as a jump in the picture. If both look alike, trust the config and wait a little.
            var now = Shot(desktop);
            if (now == null) // one colour for a moment while the new one loads
            {
                if (clock.ElapsedMilliseconds >= 3000) Close();
                return;
            }
            var sample = Sample(now);
            var jump = Difference(last, sample) > 10;
            last = sample;
            if (changedAt < 0 && changed()) changedAt = clock.ElapsedMilliseconds;
            if (!jump && (changedAt < 0 || clock.ElapsedMilliseconds - changedAt < 700) && clock.ElapsedMilliseconds < 3000) return;
            poll.Stop();
            after.Source = now;
            Animate(kind, grid);
        };
    }

    void Animate(string kind, Grid grid)
    {
        var w = grid.ActualWidth;
        var h = grid.ActualHeight;
        Func<double, double, DoubleAnimation> move = (from, to) => new DoubleAnimation(from, to, TimeSpan.FromMilliseconds(700)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut } };
        var main = move(1, 0);
        main.Completed += (s, e) => Close();
        grid.Children.Insert(kind == "Circle" ? 1 : 0, after);
        if (kind == "Circle")
        {
            var circle = new EllipseGeometry(new Point(w / 2, h / 2), 0, 0);
            after.Clip = circle;
            main.From = 0;
            main.To = Math.Sqrt(w * w + h * h) / 2;
            circle.BeginAnimation(EllipseGeometry.RadiusXProperty, main);
            circle.BeginAnimation(EllipseGeometry.RadiusYProperty, move(0, main.To.Value));
        }
        else if (kind == "Slide")
        {
            var left = new TranslateTransform();
            var right = new TranslateTransform(w, 0);
            before.RenderTransform = left;
            after.RenderTransform = right;
            left.BeginAnimation(TranslateTransform.XProperty, move(0, -w));
            main.From = w;
            right.BeginAnimation(TranslateTransform.XProperty, main);
        }
        else if (Blend.Has(kind))
        {
            var blend = new Blend(kind, after.Source, w / h);
            before.Effect = blend;
            main.From = 0;
            main.To = 1;
            main.Duration = TimeSpan.FromMilliseconds(1200);
            main.EasingFunction = null;
            blend.BeginAnimation(Blend.ProgressProperty, main);
        }
        else
        {
            if (kind == "Zoom")
            {
                var zoom = new ScaleTransform(1, 1, w / 2, h / 2);
                before.RenderTransform = zoom;
                zoom.BeginAnimation(ScaleTransform.ScaleXProperty, move(1, 1.3));
                zoom.BeginAnimation(ScaleTransform.ScaleYProperty, move(1, 1.3));
            }
            before.BeginAnimation(OpacityProperty, main);
        }
    }

    // The desktop window that holds the wallpaper: some child of it belongs to another program, not to Explorer.
    static IntPtr Desktop()
    {
        foreach (var cls in new[] { "Progman", "WorkerW" })
            for (var h = FindWindowEx(IntPtr.Zero, IntPtr.Zero, cls, null); h != IntPtr.Zero; h = FindWindowEx(IntPtr.Zero, h, cls, null))
            {
                uint own, other;
                GetWindowThreadProcessId(h, out own);
                var found = false;
                EnumChildWindows(h, (c, l) => { GetWindowThreadProcessId(c, out other); found = other != own; return !found; }, IntPtr.Zero);
                if (found) return h;
            }
        return IntPtr.Zero;
    }

    // The first monitor; the desktop window spans all of them.
    static System.Drawing.Rectangle Area(IntPtr desktop)
    {
        RECT r;
        GetWindowRect(desktop, out r);
        var all = System.Drawing.Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom);
        var first = new System.Drawing.Rectangle(0, 0, GetSystemMetrics(0), GetSystemMetrics(1));
        return all.Contains(first) ? first : all;
    }

    // null when there is nothing but one colour, which also means that Windows gave no picture
    static BitmapSource Shot(IntPtr desktop)
    {
        RECT r;
        if (!GetWindowRect(desktop, out r) || r.Right <= r.Left || r.Bottom <= r.Top) return null;
        var area = Area(desktop);
        using (var all = new System.Drawing.Bitmap(r.Right - r.Left, r.Bottom - r.Top, System.Drawing.Imaging.PixelFormat.Format32bppRgb))
        {
            using (var g = System.Drawing.Graphics.FromImage(all))
            {
                var dc = g.GetHdc();
                var ok = PrintWindow(desktop, dc, 2); // 2: with what the graphics card draws
                g.ReleaseHdc(dc);
                if (!ok) return null;
            }
            area.Offset(-r.Left, -r.Top);
            var bits = all.LockBits(area, ImageLockMode.ReadOnly, all.PixelFormat);
            try
            {
                var shot = BitmapSource.Create(area.Width, area.Height, 96, 96, PixelFormats.Bgr32, null, bits.Scan0, bits.Stride * area.Height, bits.Stride);
                var sample = Sample(shot);
                return sample.Where((v, i) => v != sample[i % 3]).Any() ? shot : null;
            }
            finally { all.UnlockBits(bits); }
        }
    }

    // 32 x 18 points spread over the picture
    static byte[] Sample(BitmapSource shot)
    {
        var values = new byte[32 * 18 * 3];
        var row = new byte[shot.PixelWidth * 4];
        for (var y = 0; y < 18; y++)
        {
            shot.CopyPixels(new Int32Rect(0, (2 * y + 1) * shot.PixelHeight / 36, shot.PixelWidth, 1), row, row.Length, 0);
            for (var x = 0; x < 32; x++) Array.Copy(row, (2 * x + 1) * shot.PixelWidth / 64 * 4, values, (y * 32 + x) * 3, 3);
        }
        return values;
    }

    static double Difference(byte[] a, byte[] b) { return a.Select((v, i) => Math.Abs(v - b[i])).Average(); }

    delegate bool EnumProc(IntPtr h, IntPtr l);
    [StructLayout(LayoutKind.Sequential)] struct RECT { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr h, EnumProc e, IntPtr l);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint process);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string cls, string name);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] static extern bool PrintWindow(IntPtr h, IntPtr dc, uint flags);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool SetProp(IntPtr h, string name, IntPtr value);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int t, uint flags);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
    [DllImport("user32.dll")] static extern int GetSystemMetrics(int i);
    [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h, uint which);
}

// Animations drawn by the graphics card: each is a few lines of HLSL that turn picture A into picture B while p goes from 0 to 1.
class Blend : ShaderEffect
{
    const string Common = @"
sampler2D a : register(s0); sampler2D b : register(s1); float p : register(c0); float wide : register(c1);
float3 A(float2 q) { return tex2Dlod(a, float4(1 - abs(1 - abs(q)), 0, 0)).rgb; } // mirrored past the edges
float3 B(float2 q) { return tex2Dlod(b, float4(1 - abs(1 - abs(q)), 0, 0)).rgb; }
float hash(float2 q) { float3 h = frac(q.xyx * .1031); h += dot(h, h.yzx + 33.33); return frac((h.x + h.y) * h.z); } // no sin(): its rounding shows as stripes
float noise(float2 q)
{
    float2 i = floor(q), f = frac(q); f = f * f * (3 - 2 * f);
    return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x), lerp(hash(i + float2(0, 1)), hash(i + 1), f.x), f.y);
}
float cloud(float2 q) { return noise(q) * .5 + noise(q * 2.1 + 7) * .27 + noise(q * 4.3 + 3) * .15 + noise(q * 8.7) * .08; }
float3 draw(float2 uv, float2 c, float s);
float4 main(float2 uv : TEXCOORD) : COLOR { return float4(saturate(draw(uv, (uv - .5) * float2(wide, 1), sin(p * 3.14159))), 1); }
float3 draw(float2 uv, float2 c, float s) {";

    static readonly Dictionary<string, string> Code = new Dictionary<string, string>
    {
        { "Ink", @"
            float m = p * 1.75 - cloud(c * 3.5 + 20) * .95 - length(c) * .5;
            float3 wet = A(uv) * (1 - .9 * smoothstep(-.14, 0, m) * s);
            return lerp(wet, B(uv) * lerp(1, smoothstep(0, .2, m), s), smoothstep(0, .025, m));" },
        { "Slash", @"
            float2 n = normalize(float2(.45, 1)), t = float2(n.y, -n.x);
            float d = dot(c, n), o = 1.15 * pow(saturate((p - .3) / .7), 2.2), side = d < 0 ? -1 : 1;
            float2 q = (c - n * o * side + t * o * .35 * side) / float2(wide, 1) + .5;
            float3 r = abs(d) >= o ? A(q) : B(uv) * lerp(.45, 1, smoothstep(.3, .9, p));
            float cut = step(dot(c, t), p / .22 * 2.4 - 1.2) * (1 - smoothstep(.3, .95, p)) * step(.001, p);
            return r + float3(1, .97, .9) * cut * (exp(-abs(abs(d) - o) * 260) * 1.6 + exp(-abs(abs(d) - o) * 35) * .45);" },
        { "Whip", @"
            float e = p * p * p * (p * (p * 6 - 15) + 10), turn = (e - step(.5, p)) * 3.14159, z = 1 - .35 * s;
            float3 r = 0;
            for (int i = 0; i < 16; i++)
            {
                float g = turn + (i / 15.0 - .5) * .7 * s * s, x = sin(g), y = cos(g);
                float2 q = float2(c.x * y - c.y * x, c.x * x + c.y * y) * z / float2(wide, 1) + .5;
                r += p < .5 ? A(q) : B(q);
            }
            return r / 16;" },
        { "Glitch", @"
            float t = floor(p * 16), row = floor(uv.y * 22 + hash(t) * 5);
            float2 cell = floor(uv * float2(14, 22) + hash(t + 5) * 3);
            float x = (hash(float2(row, t)) - .5) * .3 * step(.55, hash(float2(t, row + 9))) * s, k = .018 * s;
            float2 q = uv + float2(x, 0);
            float3 u = float3(A(q + float2(k, 0)).r, A(q).g, A(q - float2(k, 0)).b), v = float3(B(q + float2(k, 0)).r, B(q).g, B(q - float2(k, 0)).b);
            float3 r = lerp(u, v, step(hash(cell + t * 3.7), smoothstep(.15, .85, p) * 1.01 - .005));
            return r * (1 - .18 * s * step(.5, frac(uv.y * 180))) + .25 * s * step(.985, hash(cell + t)) * float3(.2, 1, .9);" },
        { "Hyperspace", @"
            float l = length(c), v = s * s, turn = atan2(c.y, c.x) * 28.648; // 180 rays
            float z = p < .5 ? 1 - .75 * p * p * 4 : 1 + 1.2 * (1 - p) * (1 - p) * 4;
            float3 r = 0;
            for (int i = 0; i < 14; i++) { float2 q = .5 + (uv - .5) * z * (1 - .55 * v * i / 14.0); r += p < .5 ? A(q) : B(q); }
            float ray = hash(float2(floor(turn), 3)), far = frac(ray * 7 + p * 2.2 - l * .35);
            float star = step(.45, ray) * smoothstep(.55, 1, far) * smoothstep(.5, .1, abs(frac(turn) - .5)) * smoothstep(.03, .5, l);
            return r / 14 * (1 - .55 * v) + star * v * float3(.75, .88, 1) * 1.3 + exp(-l * 5) * v * v * float3(.7, .85, 1.1) + smoothstep(.1, 0, abs(p - .5)) * .5;" },
        { "Burn", @"
            float f = cloud(c * 4 + 3) * .75 + (1 - uv.y) * .7, m = p * 1.6 - f, on = saturate(p * 8) * saturate((1 - p) * 8);
            float flick = .75 + .5 * noise(float2(c.x * 14, uv.y * 10 + p * 22));
            float3 r = m > 0 ? B(uv) * (1 - .55 * on * exp(-m * 9)) : A(uv) * (1 - .93 * on * smoothstep(-.13, -.01, m));
            return r + on * flick * (float3(1, .36, .05) * exp(-abs(m) * 30) * 1.3 + float3(1, .85, .4) * exp(-abs(m) * 130) + float3(.8, .16, .02) * exp(-abs(m) * 9) * .35);" },
        { "Freeze", @"
            float2 g = c * 9, i = floor(g), f = frac(g), best = 9, id = 0;
            for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++)
            {
                float2 o = float2(x, y), h = float2(hash(i + o), hash(i + o + 31)); float d = length(o + h - f);
                if (d < best.x) { best = float2(d, best.x); id = h; } else best.y = min(best.y, d);
            }
            float edge = min(min(uv.x, 1 - uv.x) * wide, min(uv.y, 1 - uv.y)), k = smoothstep(0, .42, p) * smoothstep(1, .58, p);
            float ice = smoothstep(0, .18, k * .95 - edge - (id.x - .5) * .25 - .05) * saturate(k * 6);
            float2 q = uv + (id - .5) * .07 * ice;
            float3 r = lerp(A(q), B(q), smoothstep(.42, .58, p)); float crack = smoothstep(.09, 0, best.y - best.x);
            return lerp(r, dot(r, .333) * .55 + float3(.3, .44, .56) + id.y * .12, ice * .62) + ice * (crack * .5 + pow(noise(c * 70), 6) * .5) * float3(.8, .93, 1);" },
        { "Dust", @"
            float2 cell = floor(c * 190); float h = hash(cell), t = saturate((p * 1.65 - uv.x - cloud(c * 3) * .3) / .35);
            float2 q = uv - float2(.16, -.1) * t * t - (float2(noise(c * 7 + p * 3), noise(c * 7 + 40 - p * 3)) - .5) * .22 * t;
            float keep = step(h + .002, (1 - t) * 1.01) * step(t, .999);
            return lerp(B(uv), A(q) * (1 - .45 * t) + float3(.9, .62, .32) * t * s * .35, keep);" },
        { "Anime", @"
            float l = length(c), m = p * 1.5 - (uv.x + (1 - uv.y) * .35) / 1.35, t = floor(p * 15);
            float dots = step(length(frac(c * 42) - .5), .5 * saturate(m * 7));
            float3 r = m < 0 ? A(uv) : m < .07 ? lerp(A(uv), float3(.05, .04, .1), dots) : m < .1 ? float3(.05, .04, .1) : m < .19 ? float3(1, .22, .5) : m < .22 ? 1 : m < .31 ? float3(1, .82, .15) : m < .36 ? float3(.1, .78, .95) : B(uv);
            float ray = noise(float2(atan2(c.y, c.x) * 30, t * 5)) * step(.01, s);
            return lerp(r, 1, smoothstep(.68, .76, ray) * smoothstep(.95 - .5 * s, 1.15 - .4 * s, l) * s);" },
        { "Breathe", @"
            float e = smoothstep(.2, .8, p), l = length(c); float3 u = 0, v = 0;
            float2 q = (uv - .5) * (1 - .1 * s) + .5 + c * sin(l * 16 - p * 14) * .012 * s;
            for (int i = 0; i < 12; i++) { float g = i * 2.4; float2 o = float2(cos(g), sin(g)) * sqrt(i / 12.0) * .02 * s * float2(1 / wide, 1); u += A(q + o); v += B(q + o); }
            return lerp(u, v, e) / 12 * (1 + .18 * s);" },
    };
    static readonly Dictionary<string, PixelShader> ready = new Dictionary<string, PixelShader>();

    static readonly DependencyProperty AProperty = RegisterPixelShaderSamplerProperty("A", typeof(Blend), 0);
    static readonly DependencyProperty BProperty = RegisterPixelShaderSamplerProperty("B", typeof(Blend), 1);
    static readonly DependencyProperty WideProperty = DependencyProperty.Register("Wide", typeof(double), typeof(Blend), new UIPropertyMetadata(1.0, PixelShaderConstantCallback(1)));
    public static readonly DependencyProperty ProgressProperty = DependencyProperty.Register("Progress", typeof(double), typeof(Blend), new UIPropertyMetadata(0.0, PixelShaderConstantCallback(0)));

    public Blend(string kind, ImageSource to, double wide)
    {
        PixelShader = Shader(kind);
        SetValue(BProperty, new ImageBrush(to) { Stretch = Stretch.Fill });
        SetValue(WideProperty, wide);
        UpdateShaderValue(AProperty);
        UpdateShaderValue(BProperty);
        UpdateShaderValue(WideProperty);
        UpdateShaderValue(ProgressProperty);
    }

    public static bool Has(string kind) { return Code.ContainsKey(kind); }

    // null when this computer cannot draw it
    public static PixelShader Shader(string kind)
    {
        PixelShader shader;
        if (ready.TryGetValue(kind, out shader)) return shader;
        try
        {
            if (RenderCapability.IsPixelShaderVersionSupported(3, 0))
            {
                var text = Encoding.ASCII.GetBytes(Common + Code[kind] + "}");
                IBlob code, errors;
                if (D3DCompile(text, new IntPtr(text.Length), null, IntPtr.Zero, IntPtr.Zero, "main", "ps_3_0", 0, 0, out code, out errors) >= 0)
                {
                    var bytes = new byte[code.Size().ToInt32()];
                    Marshal.Copy(code.Pointer(), bytes, 0, bytes.Length);
                    shader = new PixelShader { ShaderRenderMode = ShaderRenderMode.HardwareOnly };
                    shader.SetStreamSource(new MemoryStream(bytes));
                }
                else if (errors != null) Trace.WriteLine(kind + ": " + Marshal.PtrToStringAnsi(errors.Pointer()));
            }
        }
        catch (DllNotFoundException) { }
        return ready[kind] = shader;
    }

    [ComImport, Guid("8BA5FB08-5195-40e2-AC58-0D989C3A0102"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IBlob { [PreserveSig] IntPtr Pointer(); [PreserveSig] IntPtr Size(); }
    [DllImport("d3dcompiler_47.dll")] static extern int D3DCompile(byte[] text, IntPtr length, [MarshalAs(UnmanagedType.LPStr)] string name, IntPtr defines, IntPtr include, [MarshalAs(UnmanagedType.LPStr)] string entry, [MarshalAs(UnmanagedType.LPStr)] string target, uint flags, uint flags2, out IBlob code, out IBlob errors);
}

// Windows has no flag characters, so the flags are drawn: "colour path|colour path" on 30 x 20.
static class Flags
{
    static readonly Dictionary<string, string> All = new Dictionary<string, string>
    {
        { "en", "#012169 M0,0 30,0 30,20 0,20Z|#FFFFFF M13.89,11.66 -4.44,-0.55 -2.22,-3.88 16.11,8.34ZM13.89,8.34 32.22,-3.88 34.44,-0.55 16.11,11.66ZM16.11,8.34 34.44,20.55 32.22,23.88 13.89,11.66ZM16.11,11.66 -2.22,23.88 -4.44,20.55 13.89,8.34Z|#C8102E M14.26,11.11 -4.07,-1.11 -3.33,-2.22 15,10ZM14.26,8.89 32.59,-3.33 33.33,-2.22 15,10ZM15.74,8.89 34.07,21.11 33.33,22.22 15,10ZM15.74,11.11 -2.59,23.33 -3.33,22.22 15,10Z|#FFFFFF M11.67,0 18.33,0 18.33,20 11.67,20ZM0,6.67 30,6.67 30,13.33 0,13.33Z|#C8102E M13,0 17,0 17,20 13,20ZM0,8 30,8 30,12 0,12Z" },
        { "de", "#000000 M0,0 30,0 30,20 0,20Z|#DD0000 M0,6.67 30,6.67 30,20 0,20Z|#FFCE00 M0,13.33 30,13.33 30,20 0,20Z" },
        { "es", "#AA151B M0,0 30,0 30,20 0,20Z|#F1BF00 M0,5 30,5 30,15 0,15Z" },
        { "fr", "#0055A4 M0,0 30,0 30,20 0,20Z|#FFFFFF M10,0 30,0 30,20 10,20Z|#EF4135 M20,0 30,0 30,20 20,20Z" },
        { "it", "#009246 M0,0 30,0 30,20 0,20Z|#FFFFFF M10,0 30,0 30,20 10,20Z|#CE2B37 M20,0 30,0 30,20 20,20Z" },
        { "pl", "#FFFFFF M0,0 30,0 30,20 0,20Z|#DC143C M0,10 30,10 30,20 0,20Z" },
        { "pt", "#009C3B M0,0 30,0 30,20 0,20Z|#FFDF00 M2.4,10 15,2.4 27.6,10 15,17.6Z|#002776 M10,10A5,5 0 1 1 20,10A5,5 0 1 1 10,10Z|#FFFFFF M19.77,11.49 18.79,10.7 17.68,10 16.49,9.43 15.31,9.02 14.08,8.74 12.78,8.59 11.46,8.59 10.22,8.73 10.65,7.59 11.9,7.5 13.15,7.54 14.39,7.7 15.54,7.97 16.73,8.37 17.87,8.89 18.95,9.52 19.96,10.25Z" },
        { "tr", "#E30A17 M0,0 30,0 30,20 0,20Z|#FFFFFF M5,10A5,5 0 1 1 15,10A5,5 0 1 1 5,10Z|#E30A17 M7.25,10A4,4 0 1 1 15.25,10A4,4 0 1 1 7.25,10Z|#FFFFFF M13.9,10 15.63,9.44 15.63,7.62 16.7,9.09 18.42,8.53 17.35,10 18.42,11.47 16.7,10.91 15.63,12.38 15.63,10.56Z" },
        { "cs", "#FFFFFF M0,0 30,0 30,20 0,20Z|#D7141A M0,10 30,10 30,20 0,20Z|#11457E M0,0 15,10 0,20Z" },
        { "ru", "#FFFFFF M0,0 30,0 30,20 0,20Z|#0039A6 M0,6.67 30,6.67 30,20 0,20Z|#D52B1E M0,13.33 30,13.33 30,20 0,20Z" },
        { "uk", "#0057B7 M0,0 30,0 30,20 0,20Z|#FFD700 M0,10 30,10 30,20 0,20Z" },
        { "zh-Hans", "#EE1C25 M0,0 30,0 30,20 0,20Z|#FFFF00 M5,2 5.67,4.07 7.85,4.07 6.09,5.35 6.76,7.43 5,6.15 3.24,7.43 3.91,5.35 2.15,4.07 4.33,4.07ZM9.14,2.51 9.62,1.97 9.25,1.34 9.91,1.63 10.39,1.08 10.33,1.8 11,2.09 10.29,2.25 10.22,2.97 9.85,2.35ZM11.01,4.14 11.66,3.82 11.56,3.1 12.07,3.62 12.72,3.3 12.38,3.95 12.88,4.47 12.17,4.34 11.83,4.99 11.73,4.27ZM11.04,6.73 11.76,6.7 11.96,6 12.21,6.68 12.94,6.66 12.37,7.1 12.62,7.79 12.01,7.38 11.44,7.83 11.64,7.13ZM9.22,8.38 9.9,8.63 10.35,8.06 10.32,8.79 11,9.05 10.3,9.24 10.26,9.96 9.87,9.36 9.16,9.55 9.62,8.98Z" },
        { "zh-Hant", "#FE0000 M0,0 30,0 30,20 0,20Z|#000095 M0,0 15,0 15,10 0,10Z|#FFFFFF M7.5,1.25 8.03,3.01 9.38,1.75 8.96,3.54 10.75,3.12 9.49,4.47 11.25,5 9.49,5.53 10.75,6.88 8.96,6.46 9.38,8.25 8.03,6.99 7.5,8.75 6.97,6.99 5.63,8.25 6.04,6.46 4.25,6.88 5.51,5.53 3.75,5 5.51,4.47 4.25,3.12 6.04,3.54 5.62,1.75 6.97,3.01Z|#000095 M5.37,5A2.13,2.13 0 1 1 9.63,5A2.13,2.13 0 1 1 5.37,5Z|#FFFFFF M5.62,5A1.88,1.88 0 1 1 9.38,5A1.88,1.88 0 1 1 5.62,5Z" },
        { "ja", "#FFFFFF M0,0 30,0 30,20 0,20Z|#BC002D M9,10A6,6 0 1 1 21,10A6,6 0 1 1 9,10Z" },
        { "ko", "#FFFFFF M0,0 30,0 30,20 0,20Z|#0047A0 M10,10A5,5 0 1 1 20,10A5,5 0 1 1 10,10Z|#CD2E3A M10.84,7.23A5,5 0 0 1 19.16,12.77A2.5,2.5 0 0 0 15,10A2.5,2.5 0 0 1 10.84,7.23Z|#000000 M7.37,7.92 6.67,7.45 9.45,3.29 10.15,3.76ZM6.33,7.23 5.63,6.76 8.41,2.6 9.11,3.07ZM5.29,6.53 4.59,6.07 7.37,1.91 8.07,2.37ZM19.85,3.76 20.55,3.29 21.82,5.2 21.12,5.67ZM21.36,6.01 22.06,5.55 23.33,7.45 22.63,7.92ZM20.89,3.07 21.59,2.6 24.37,6.76 23.67,7.23ZM21.93,2.37 22.63,1.91 23.9,3.81 23.2,4.28ZM23.44,4.63 24.14,4.16 25.41,6.07 24.71,6.53ZM10.15,16.24 9.45,16.71 6.67,12.55 7.37,12.08ZM9.11,16.93 8.41,17.4 7.14,15.49 7.84,15.03ZM7.6,14.68 6.9,15.14 5.63,13.24 6.33,12.77ZM8.07,17.63 7.37,18.09 4.59,13.93 5.29,13.47ZM22.63,12.08 23.33,12.55 22.06,14.45 21.36,13.99ZM21.12,14.33 21.82,14.8 20.55,16.71 19.85,16.24ZM23.67,12.77 24.37,13.24 23.1,15.14 22.4,14.68ZM22.16,15.03 22.86,15.49 21.59,17.4 20.89,16.93ZM24.71,13.47 25.41,13.93 24.14,15.84 23.44,15.37ZM23.2,15.72 23.9,16.19 22.63,18.09 21.93,17.63Z" }
    };

    // null for a language without a flag
    public static FrameworkElement Get(string language)
    {
        string text;
        if (!All.TryGetValue(language, out text)) return null;
        var flag = new DrawingGroup { ClipGeometry = new RectangleGeometry(new Rect(0, 0, 30, 20)) };
        foreach (var part in text.Split('|'))
        {
            var at = part.IndexOf(' ');
            flag.Children.Add(new GeometryDrawing((Brush)new BrushConverter().ConvertFromInvariantString(part.Substring(0, at)), null, Geometry.Parse("F1 " + part.Substring(at + 1))));
        }
        return new Border { Width = 24, Height = 16, CornerRadius = new CornerRadius(2.5), Background = new DrawingBrush(flag), BorderBrush = new SolidColorBrush(Color.FromArgb(0x50, 0x80, 0x80, 0x80)), BorderThickness = new Thickness(1) };
    }
}

class Widget : Window
{
    static string T(string english) { return Text.T(english); }

    int offset = Settings.Get("Offset", -1); // from the left edge of the bar; -1: not moved yet, so next to the clock
    double barWidth = SystemParameters.PrimaryScreenWidth;
    static bool light; // the taskbar is light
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
    string animation = Settings.Get("Animation", "Fade"); // "none", "mod" or a name from Engine.Animations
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
        Language = XmlLanguage.GetLanguage(Text.Language); // picks the right shapes of Chinese, Japanese and Korean characters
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
            Switch(pending);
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
    static Brush Ink { get { return light ? Brushes.Black : Brushes.White; } }
    static Brush Dim { get { return Gray(light ? (byte)0x40 : (byte)0xC8); } }

    static TextBlock Glyph(string g)
    {
        return new TextBlock { Text = g, FontFamily = new FontFamily("Segoe MDL2 Assets"), FontSize = 12, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
    }

    static Button MakeButton(UIElement content, string name, RoutedEventHandler click)
    {
        var frame = new FrameworkElementFactory(typeof(Border));
        frame.SetValue(Border.BackgroundProperty, Brushes.Transparent);
        frame.AppendChild(new FrameworkElementFactory(typeof(ContentPresenter)));
        var b = new Button { Content = content, ToolTip = name, Focusable = false, Cursor = Cursors.Hand, Foreground = Dim, Template = new ControlTemplate(typeof(Button)) { VisualTree = frame } };
        AutomationProperties.SetName(b, name);
        b.MouseEnter += (s, e) => b.Foreground = Ink;
        b.MouseLeave += (s, e) => b.Foreground = (Brush)b.Tag ?? Dim;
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
        pending = pool[at < 0 ? 0 : Engine.Step(at, delta, pool.Count)];
        Show(list.IndexOf(pending));
        apply.Stop();
        apply.Start();
    }

    string shownId;
    Wallpaper pending; // chosen here, not loaded yet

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

    void Switch(Wallpaper w)
    {
        if (animation == "none") Open(w);
        else if (animation == "mod" && Engine.ModOpen(w, animation)) { if (paused) TogglePause(); }
        else Cover.Play(animation, () => Open(w), () => Engine.CurrentId() == w.Id);
    }

    void PickRandom()
    {
        if (!Filtered && animation == "mod" && Engine.Mod("Random")) { if (paused) TogglePause(); return; }
        list = Engine.List();
        var pool = Pool();
        pool.RemoveAll(w => w.Id == shownId);
        if (pool.Count == 0) return;
        pending = pool[new Random().Next(pool.Count)];
        Show(list.IndexOf(pending));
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

    MenuItem Check(string text, bool on, bool enabled, Action run)
    {
        var item = Add(null, text, enabled, run);
        item.IsChecked = on;
        return item;
    }
    void Line() { menu.Items.Add(new Separator()); }

    void NewMenu()
    {
        HidePreview();
        menu = (ContextMenu)XamlReader.Parse(MenuXaml);
        menu.Language = Language;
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

    int Fit(int x) { return Math.Max(0, Math.Min((int)barWidth - WidthPx, x)); }

    int shownAt;

    // The left side holds Start or the weather on many computers, and programs fill the bar from there.
    // Whatever Windows keeps to the right of the program buttons (news, hidden icons, the clock) starts the busy part.
    int BesideClock(IntPtr bar, RECT b, double scale)
    {
        RECT programs, r;
        if (!GetWindowRect(FindWindowEx(bar, IntPtr.Zero, "ReBarWindow32", null), out programs)) return 57;
        var right = b.Right;
        for (var h = FindWindowEx(bar, IntPtr.Zero, null, null); h != IntPtr.Zero; h = FindWindowEx(bar, h, null, null))
            if (IsWindowVisible(h) && GetWindowRect(h, out r) && r.Right > r.Left && r.Left >= programs.Right && r.Left < right) right = r.Left;
        return (int)((right - b.Left) / scale) - WidthPx - 4;
    }

    const string ThemeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

    void FollowTheme()
    {
        bool now;
        using (var k = Registry.CurrentUser.OpenSubKey(ThemeKey)) now = k != null && (k.GetValue("SystemUsesLightTheme") as int? ?? 0) != 0;
        if (now == light) return;
        light = now;
        title.Foreground = Ink;
        kind.Foreground = Gray(light ? (byte)0x58 : (byte)0x98);
        foreach (var b in ((DockPanel)Content).Children.OfType<Button>()) b.Foreground = (Brush)b.Tag ?? Dim;
    }

    void Shift(int by)
    {
        offset = Fit((offset < 0 ? shownAt : Fit(offset)) + by);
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
        Line();
        foreach (var name in Cover.Kinds) pick(name, name, true);
        pick("Random animation", "Random animation", true);
        PopUp();
    }

    void OpenLanguages()
    {
        NewMenu();
        var saved = Settings.Get("Language", "");
        Func<string, string, MenuItem> pick = (text, language) => Check(text, saved == language, true, () => { Settings.Save("Language", language); Restart(); });
        pick(T("Same as Windows"), "");
        Line();
        foreach (var language in Text.Languages) pick(new CultureInfo(language).NativeName, language).Icon = Flags.Get(language);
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
                <Grid.ColumnDefinitions><ColumnDefinition Width='30'/><ColumnDefinition Width='Auto'/><ColumnDefinition/></Grid.ColumnDefinitions>
                <TextBlock x:Name='icon' Text='{TemplateBinding Tag}' FontFamily='Segoe MDL2 Assets' FontSize='12' Foreground='#9A9A9A' HorizontalAlignment='Center' VerticalAlignment='Center'/>
                <Ellipse x:Name='dot' Width='6' Height='6' Fill='#0A84FF' Visibility='Collapsed'/>
                <ContentPresenter x:Name='picture' Grid.Column='1' ContentSource='Icon' VerticalAlignment='Center' Margin='0,0,10,0'/>
                <ContentPresenter Grid.Column='2' ContentSource='Header' VerticalAlignment='Center' Margin='0,0,18,1'/>
              </Grid>
            </Border>
            <ControlTemplate.Triggers>
              <Trigger Property='Icon' Value='{x:Null}'><Setter TargetName='picture' Property='Visibility' Value='Collapsed'/></Trigger>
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
        <ScrollViewer VerticalScrollBarVisibility='Auto'><ItemsPresenter KeyboardNavigation.DirectionalNavigation='Cycle'/></ScrollViewer>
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
        filter.Tag = Filtered ? new SolidColorBrush(Color.FromRgb(0x0A, 0x84, 0xFF)) : null;
        filter.Foreground = (Brush)filter.Tag ?? Dim;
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
        // While a switch is under way the config may still name the wallpaper before it.
        var id = apply.IsEnabled || Cover.Active ? null : Engine.CurrentId();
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
        var show = bar != IntPtr.Zero && IsWindowVisible(bar) && GetWindowRect(bar, out r) && r.Right - r.Left > r.Bottom - r.Top && !FullScreenApp();
        if (!show) { HidePreview(); ShowWindow(hwnd, SW_HIDE); return; }
        GetWindowRect(bar, out r);
        var scale = PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice.M11;
        FollowTheme();
        // 48 on Windows 11, 40 on Windows 10, 30 there with small buttons
        var height = (r.Bottom - r.Top) / scale;
        cover.Width = cover.Height = Math.Max(16, Math.Min(38, height - 6));
        kind.Visibility = height < 36 ? Visibility.Collapsed : Visibility.Visible;
        barWidth = (r.Right - r.Left) / scale;
        shownAt = Fit(offset < 0 ? BesideClock(bar, r, scale) : offset);
        uint flags = SWP_NOACTIVATE | SWP_SHOWWINDOW;
        if (!IsAbove(bar)) flags |= SWP_NOZORDER;
        SetWindowPos(hwnd, HWND_TOPMOST, r.Left + (int)(shownAt * scale), r.Top, (int)(WidthPx * scale), r.Bottom - r.Top, flags);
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
    static readonly string[] ShellWindows = { "Progman", "WorkerW", "Windows.UI.Core.CoreWindow", "XamlExplorerHostIslandWindow", "MultitaskingViewFrame" };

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
        if (!Text.Complete) return 7;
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
