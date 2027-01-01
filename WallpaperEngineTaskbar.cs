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

[assembly: System.Reflection.AssemblyVersion("1.6.0")] // the tag of the release, for "Check for updates"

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
        "Compact mode", "Preview on hover", "Start with Windows", "Move left", "Move right", "Place…", "Automatic", "On the taskbar", "Anywhere: drag it", "Background",
        "Language…", "Same as Windows", "Restart widget", "Close widget",
        "All", "No category", "Any", "G - All ages", "PG13 - Parental guidance", "R - Mature",
        "Change automatically…", "Never", "Every {0} min", "Category by time of day:", "Morning", "Day", "Evening", "Night", "Do not change", "Hotkeys…", "Another program uses these keys:", "Check for updates", "This is the latest version:", "There is a new version. Open its page?", "GitHub cannot be reached. Try again later."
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
            "Kompakter Modus", "Vorschau beim Daraufzeigen", "Mit Windows starten", "Nach links verschieben", "Nach rechts verschieben", "Position…", "Automatisch", "Auf der Taskleiste", "Überall: einfach ziehen", "Hintergrundfläche",
            "Sprache…", "Wie Windows", "Widget neu starten", "Widget schließen",
            "Alle", "Ohne Kategorie", "Beliebig", "Ohne Altersbeschränkung", "12+ / Jugendfrei", "18+ / Nicht jugendfrei",
            "Automatisch wechseln…", "Nie", "Alle {0} Min.", "Kategorie nach Tageszeit:", "Morgen", "Tag", "Abend", "Nacht", "Nicht ändern", "Tastenkürzel…", "Ein anderes Programm verwendet diese Tasten:", "Nach Updates suchen", "Das ist die neueste Version:", "Es gibt eine neue Version. Seite öffnen?", "GitHub ist nicht erreichbar. Versuche es später erneut." } },
        { "es", new[] {
            "Wallpaper Engine no está instalado", "No se puede leer este archivo. Corrígelo o elimínalo:", "No se puede guardar este archivo:",
            "Elegir fondo", "Fondo siguiente", "Fondo anterior", "Pausar", "Reanudar", "Fondo aleatorio", "Categoría",
            "Etiquetar este fondo…", "Nueva categoría…", "Nombre de la categoría", "Recargar fondo", "Silenciar", "Página de Workshop", "Carpeta del fondo",
            "Abrir Wallpaper Engine", "Animación…", "Sin animación", "Como en el mod",
            "Fundido", "Círculo", "Deslizamiento", "Zoom", "Tinta", "Corte", "Giro",
            "Glitch", "Hiperespacio", "Fuego", "Hielo", "Polvo", "Anime", "Respiración", "Animación aleatoria",
            "Modo compacto", "Vista previa al pasar el cursor", "Iniciar con Windows", "Mover a la izquierda", "Mover a la derecha", "Posición…", "Automática", "En la barra de tareas", "Donde quieras: arrástralo", "Fondo del widget",
            "Idioma…", "Igual que Windows", "Reiniciar widget", "Cerrar widget",
            "Todos", "Sin categoría", "Cualquiera", "G - Todas las edades", "PG13 - Guía parental", "R - Para adultos",
            "Cambiar automáticamente…", "Nunca", "Cada {0} min", "Categoría según la hora:", "Mañana", "Tarde", "Noche", "Madrugada", "No cambiar", "Atajos de teclado…", "Otro programa usa estas teclas:", "Buscar actualizaciones", "Esta es la última versión:", "Hay una versión nueva. ¿Abrir su página?", "No se puede acceder a GitHub. Inténtalo más tarde." } },
        { "fr", new[] {
            "Wallpaper Engine n'est pas installé", "Impossible de lire ce fichier. Corrige-le ou supprime-le :", "Impossible d'enregistrer ce fichier :",
            "Choisir un fond d'écran", "Fond d'écran suivant", "Fond d'écran précédent", "Pause", "Reprendre", "Fond d'écran aléatoire", "Catégorie",
            "Classer ce fond d'écran…", "Nouvelle catégorie…", "Nom de la catégorie", "Recharger le fond d'écran", "Couper le son", "Page du Workshop", "Dossier du fond d'écran",
            "Ouvrir Wallpaper Engine", "Animation…", "Aucune animation", "Comme dans le mod",
            "Fondu", "Cercle", "Glissement", "Zoom", "Encre", "Entaille", "Tourbillon",
            "Glitch", "Hyperespace", "Combustion", "Givre", "Poussière", "Anime", "Respiration", "Animation aléatoire",
            "Mode compact", "Aperçu au survol", "Lancer au démarrage de Windows", "Déplacer vers la gauche", "Déplacer vers la droite", "Position…", "Automatique", "Sur la barre des tâches", "N'importe où : fais-le glisser", "Arrière-plan du widget",
            "Langue…", "Comme Windows", "Redémarrer le widget", "Fermer le widget",
            "Tous", "Sans catégorie", "Peu importe", "Pour tout public", "13 ans minimum", "Adulte",
            "Changer automatiquement…", "Jamais", "Toutes les {0} min", "Catégorie selon l'heure :", "Matin", "Journée", "Soir", "Nuit", "Ne pas changer", "Raccourcis clavier…", "Un autre programme utilise ces touches :", "Rechercher des mises à jour", "C'est la dernière version :", "Une nouvelle version est disponible. Ouvrir sa page ?", "GitHub est inaccessible. Réessaie plus tard." } },
        { "it", new[] {
            "Wallpaper Engine non è installato", "Impossibile leggere questo file. Correggilo o eliminalo:", "Impossibile salvare questo file:",
            "Scegli uno sfondo", "Sfondo successivo", "Sfondo precedente", "Pausa", "Riprendi", "Sfondo casuale", "Categoria",
            "Classifica questo sfondo…", "Nuova categoria…", "Nome della categoria", "Ricarica sfondo", "Disattiva audio", "Pagina del Workshop", "Cartella dello sfondo",
            "Apri Wallpaper Engine", "Animazione…", "Nessuna animazione", "Come nella mod",
            "Dissolvenza", "Cerchio", "Scorrimento", "Zoom", "Inchiostro", "Taglio", "Rotazione",
            "Glitch", "Iperspazio", "Fuoco", "Ghiaccio", "Polvere", "Anime", "Respiro", "Animazione casuale",
            "Modalità compatta", "Anteprima al passaggio del mouse", "Avvia con Windows", "Sposta a sinistra", "Sposta a destra", "Posizione…", "Automatica", "Sulla barra delle applicazioni", "Ovunque: trascinalo", "Sfondo del widget",
            "Lingua…", "Come Windows", "Riavvia widget", "Chiudi widget",
            "Tutti", "Senza categoria", "Qualsiasi", "G: tutte le età", "PG13: dai 13 anni", "R: età adulta",
            "Cambia automaticamente…", "Mai", "Ogni {0} min", "Categoria in base all'ora:", "Mattina", "Giorno", "Sera", "Notte", "Non cambiare", "Tasti di scelta rapida…", "Un altro programma usa questi tasti:", "Cerca aggiornamenti", "Questa è l'ultima versione:", "È disponibile una nuova versione. Aprire la pagina?", "GitHub non è raggiungibile. Riprova più tardi." } },
        { "pl", new[] {
            "Wallpaper Engine nie jest zainstalowany", "Nie można odczytać tego pliku. Napraw go lub usuń:", "Nie można zapisać tego pliku:",
            "Wybierz tapetę", "Następna tapeta", "Poprzednia tapeta", "Wstrzymaj", "Wznów", "Losowa tapeta", "Kategoria",
            "Oznacz tę tapetę…", "Nowa kategoria…", "Nazwa kategorii", "Załaduj tapetę ponownie", "Wycisz", "Strona w Warsztacie", "Folder tapety",
            "Otwórz Wallpaper Engine", "Animacja…", "Bez animacji", "Jak w modyfikacji",
            "Przenikanie", "Okrąg", "Przesunięcie", "Przybliżenie", "Atrament", "Cięcie", "Wirowanie",
            "Glitch", "Hiperprzestrzeń", "Spalanie", "Zamarzanie", "Pył", "Anime", "Oddech", "Losowa animacja",
            "Tryb kompaktowy", "Podgląd po najechaniu", "Uruchamiaj z systemem Windows", "Przesuń w lewo", "Przesuń w prawo", "Położenie…", "Automatyczne", "Na pasku zadań", "Dowolne: przeciągnij", "Tło widżetu",
            "Język…", "Jak w systemie Windows", "Uruchom widżet ponownie", "Zamknij widżet",
            "Wszystkie", "Bez kategorii", "Dowolne", "G – dla każdego", "PG13 – nadzór rodziców", "R – dla dorosłych",
            "Zmieniaj automatycznie…", "Nigdy", "Co {0} min", "Kategoria według pory dnia:", "Rano", "Dzień", "Wieczór", "Noc", "Nie zmieniaj", "Skróty klawiszowe…", "Inny program używa tych klawiszy:", "Sprawdź aktualizacje", "To jest najnowsza wersja:", "Jest nowa wersja. Otworzyć jej stronę?", "Nie można połączyć się z GitHubem. Spróbuj później." } },
        { "pt", new[] {
            "O Wallpaper Engine não está instalado", "Não é possível ler este arquivo. Corrija ou exclua:", "Não é possível salvar este arquivo:",
            "Escolher papel de parede", "Próximo papel de parede", "Papel de parede anterior", "Pausar", "Retomar", "Papel de parede aleatório", "Categoria",
            "Classificar este papel de parede…", "Nova categoria…", "Nome da categoria", "Recarregar papel de parede", "Silenciar", "Página da Oficina", "Pasta do papel de parede",
            "Abrir o Wallpaper Engine", "Animação…", "Sem animação", "Como no mod",
            "Esmaecer", "Círculo", "Deslizar", "Zoom", "Tinta", "Corte", "Giro",
            "Glitch", "Hiperespaço", "Fogo", "Gelo", "Poeira", "Anime", "Respiração", "Animação aleatória",
            "Modo compacto", "Prévia ao passar o mouse", "Iniciar com o Windows", "Mover para a esquerda", "Mover para a direita", "Posição…", "Automática", "Na barra de tarefas", "Em qualquer lugar: arraste", "Fundo do widget",
            "Idioma…", "Igual ao Windows", "Reiniciar widget", "Fechar widget",
            "Todos", "Sem categoria", "Qualquer um", "Classificação livre", "Recomendado para 13+", "Recomendado para 17+",
            "Trocar automaticamente…", "Nunca", "A cada {0} min", "Categoria por horário:", "Manhã", "Tarde", "Noite", "Madrugada", "Não mudar", "Atalhos de teclado…", "Outro programa usa estas teclas:", "Procurar atualizações", "Esta é a versão mais recente:", "Há uma nova versão. Abrir a página dela?", "Não foi possível acessar o GitHub. Tente mais tarde." } },
        { "tr", new[] {
            "Wallpaper Engine yüklü değil", "Bu dosya okunamıyor. Düzelt veya sil:", "Bu dosya kaydedilemiyor:",
            "Duvar kağıdı seç", "Sonraki duvar kağıdı", "Önceki duvar kağıdı", "Duraklat", "Devam et", "Rastgele duvar kağıdı", "Kategori",
            "Bu duvar kağıdını etiketle…", "Yeni kategori…", "Kategori adı", "Duvar kağıdını yeniden yükle", "Sesi kapat", "Atölye sayfası", "Duvar kağıdı klasörü",
            "Wallpaper Engine'i aç", "Animasyon…", "Animasyon yok", "Moddaki gibi",
            "Solma", "Daire", "Kayma", "Yakınlaştırma", "Mürekkep", "Kesik", "Dönüş",
            "Glitch", "Hiperuzay", "Yanma", "Donma", "Toz", "Anime", "Nefes", "Rastgele animasyon",
            "Kompakt mod", "Üzerine gelince önizleme", "Windows ile başlat", "Sola taşı", "Sağa taşı", "Konum…", "Otomatik", "Görev çubuğunda", "Herhangi bir yer: sürükle", "Widget arka planı",
            "Dil…", "Windows ile aynı", "Widget'ı yeniden başlat", "Widget'ı kapat",
            "Tümü", "Kategorisiz", "Herhangi biri", "G - Tüm yaşlar", "PG13 - Ebeveynle", "R - Yetişkin",
            "Otomatik değiştir…", "Asla", "Her {0} dk", "Günün saatine göre kategori:", "Sabah", "Gündüz", "Akşam", "Gece", "Değiştirme", "Kısayol tuşları…", "Bu tuşları başka bir program kullanıyor:", "Güncellemeleri denetle", "En son sürüm bu:", "Yeni bir sürüm var. Sayfası açılsın mı?", "GitHub'a ulaşılamıyor. Daha sonra tekrar dene." } },
        { "cs", new[] {
            "Wallpaper Engine není nainstalován", "Tento soubor nelze přečíst. Oprav ho nebo odstraň:", "Tento soubor nelze uložit:",
            "Vybrat pozadí", "Další pozadí", "Předchozí pozadí", "Pozastavit", "Pokračovat", "Náhodné pozadí", "Kategorie",
            "Zařadit toto pozadí…", "Nová kategorie…", "Název kategorie", "Znovu načíst pozadí", "Ztlumit", "Stránka ve Workshopu", "Složka pozadí",
            "Otevřít Wallpaper Engine", "Animace…", "Bez animace", "Jako v modu",
            "Prolnutí", "Kruh", "Posunutí", "Přiblížení", "Inkoust", "Seknutí", "Roztočení",
            "Glitch", "Hyperprostor", "Spálení", "Zamrznutí", "Prach", "Anime", "Dýchání", "Náhodná animace",
            "Kompaktní režim", "Náhled při najetí myší", "Spouštět s Windows", "Posunout doleva", "Posunout doprava", "Umístění…", "Automaticky", "Na hlavním panelu", "Kdekoli: přetáhni ho", "Podklad widgetu",
            "Jazyk…", "Podle Windows", "Restartovat widget", "Zavřít widget",
            "Všechna", "Bez kategorie", "Libovolná", "G - Vhodné pro všechny", "PG13 - Od 13 let", "R - Pro dospělé",
            "Měnit automaticky…", "Nikdy", "Každých {0} min", "Kategorie podle denní doby:", "Ráno", "Den", "Večer", "Noc", "Neměnit", "Klávesové zkratky…", "Tyto klávesy používá jiný program:", "Zkontrolovat aktualizace", "Toto je nejnovější verze:", "Je k dispozici nová verze. Otevřít její stránku?", "GitHub není dostupný. Zkus to později." } },
        { "uk", new[] {
            "Wallpaper Engine не знайдено", "Не вдалося прочитати файл. Виправ або видали його:", "Не вдалося зберегти файл:",
            "Вибрати шпалери", "Наступні шпалери", "Попередні шпалери", "Пауза", "Продовжити", "Випадкові шпалери", "Категорія",
            "Позначити ці шпалери…", "Нова категорія…", "Назва категорії", "Перезавантажити шпалери", "Без звуку", "Сторінка в Майстерні", "Папка шпалер",
            "Відкрити Wallpaper Engine", "Анімація…", "Без анімації", "Як у моді",
            "Розчинення", "Коло", "Зсув", "Наближення", "Чорнило", "Розріз", "Обертання",
            "Глітч", "Гіперпростір", "Вогонь", "Мороз", "Пил", "Аніме", "Дихання", "Випадкова анімація",
            "Компактний режим", "Перегляд при наведенні", "Запускати з Windows", "Посунути ліворуч", "Посунути праворуч", "Розташування…", "Автоматично", "На панелі завдань", "Будь-де: перетягни мишкою", "Підкладка",
            "Мова…", "Як у Windows", "Перезапустити віджет", "Закрити віджет",
            "Усі", "Без категорії", "Будь-які", "G — будь-який вік", "PG13 — нагляд батьків", "R — для дорослих",
            "Змінювати автоматично…", "Ніколи", "Кожні {0} хв", "Категорія за часом доби:", "Ранок", "День", "Вечір", "Ніч", "Не змінювати", "Гарячі клавіші…", "Ці клавіші використовує інша програма:", "Перевірити оновлення", "Це найновіша версія:", "Є нова версія. Відкрити її сторінку?", "Не вдалося зв'язатися з GitHub. Спробуй пізніше." } },
        { "ru", new[] {
            "Wallpaper Engine не найден", "Не удалось прочитать файл. Исправь или удали его:", "Не удалось сохранить файл:",
            "Выбрать обои", "Следующие обои", "Предыдущие обои", "Пауза", "Продолжить", "Случайные обои", "Категория",
            "Разметить эти обои…", "Новая категория…", "Название категории", "Перезагрузить обои", "Без звука", "Страница в Мастерской", "Папка обоев",
            "Открыть Wallpaper Engine", "Анимация…", "Без анимации", "Как в моде",
            "Растворение", "Круг", "Сдвиг", "Приближение", "Чернила", "Разрез", "Вращение",
            "Глитч", "Гиперпространство", "Огонь", "Мороз", "Пыль", "Аниме", "Дыхание", "Случайная анимация",
            "Компактный режим", "Предпросмотр при наведении", "Запускать с Windows", "Сдвинуть влево", "Сдвинуть вправо", "Расположение…", "Автоматически", "На панели задач", "Где угодно: перетащи мышью", "Подложка",
            "Язык…", "Как в Windows", "Перезапустить виджет", "Закрыть виджет",
            "Все", "Без категории", "Любые", "0+ (для всех возрастов)", "12+ (с ограничениями)", "18+ (для взрослых)",
            "Менять автоматически…", "Никогда", "Каждые {0} мин", "Категория по времени суток:", "Утро", "День", "Вечер", "Ночь", "Не менять", "Горячие клавиши…", "Эти клавиши использует другая программа:", "Проверить обновления", "Это самая новая версия:", "Есть новая версия. Открыть её страницу?", "Не удалось связаться с GitHub. Попробуй позже." } },
        { "zh-Hans", new[] {
            "未安装 Wallpaper Engine", "无法读取此文件，请修复或删除：", "无法保存此文件：",
            "选择壁纸", "下一张壁纸", "上一张壁纸", "暂停", "继续", "随机壁纸", "类别",
            "为此壁纸分类…", "新建类别…", "类别名称", "重新加载壁纸", "静音", "创意工坊页面", "壁纸文件夹",
            "打开 Wallpaper Engine", "动画…", "无动画", "与模组一致",
            "淡入淡出", "圆形", "滑动", "缩放", "水墨", "斩击", "旋转",
            "故障", "超空间", "燃烧", "冰冻", "尘埃", "动漫", "呼吸", "随机动画",
            "紧凑模式", "悬停时预览", "开机时启动", "左移", "右移", "位置…", "自动", "在任务栏上", "任意位置：拖动即可", "小组件背景",
            "语言…", "与 Windows 相同", "重启小组件", "关闭小组件",
            "全部", "无类别", "不限", "大众级（G）", "家长指导级（PG-13）", "限制级/成人级（R-18）",
            "自动更换…", "从不", "每 {0} 分钟", "按时段选择类别：", "早晨", "白天", "晚上", "深夜", "不更改", "快捷键…", "其他程序正在使用这些按键：", "检查更新", "已是最新版本：", "有新版本。要打开其页面吗？", "无法连接 GitHub，请稍后再试。" } },
        { "zh-Hant", new[] {
            "未安裝 Wallpaper Engine", "無法讀取此檔案，請修復或刪除：", "無法儲存此檔案：",
            "選擇桌布", "下一張桌布", "上一張桌布", "暫停", "繼續", "隨機桌布", "類別",
            "為此桌布分類…", "新增類別…", "類別名稱", "重新載入桌布", "靜音", "工作坊頁面", "桌布資料夾",
            "開啟 Wallpaper Engine", "動畫…", "無動畫", "與模組相同",
            "淡入淡出", "圓形", "滑動", "縮放", "水墨", "斬擊", "旋轉",
            "故障", "超空間", "燃燒", "冰凍", "塵埃", "動漫", "呼吸", "隨機動畫",
            "精簡模式", "滑鼠停留時預覽", "開機時啟動", "向左移", "向右移", "位置…", "自動", "在工作列上", "任意位置：拖曳即可", "小工具背景",
            "語言…", "與 Windows 相同", "重新啟動小工具", "關閉小工具",
            "全部", "無類別", "不限", "G - 適合所有年齡層", "PG13 - 家長指導級", "R - 成人分級",
            "自動更換…", "永不", "每 {0} 分鐘", "依時段選擇類別：", "早晨", "白天", "晚上", "深夜", "不變更", "快速鍵…", "其他程式正在使用這些按鍵：", "檢查更新", "已是最新版本：", "有新版本。要開啟其頁面嗎？", "無法連線至 GitHub，請稍後再試。" } },
        { "ja", new[] {
            "Wallpaper Engine がインストールされていません", "このファイルを読み取れません。修正するか削除してください：", "このファイルを保存できません：",
            "壁紙を選択", "次の壁紙", "前の壁紙", "一時停止", "再開", "ランダムな壁紙", "カテゴリ",
            "この壁紙を分類…", "新しいカテゴリ…", "カテゴリ名", "壁紙を再読み込み", "ミュート", "ワークショップページ", "壁紙のフォルダー",
            "Wallpaper Engine を開く", "アニメーション…", "アニメーションなし", "MOD の設定に従う",
            "フェード", "サークル", "スライド", "ズーム", "インク", "斬撃", "スピン",
            "グリッチ", "ハイパースペース", "燃焼", "凍結", "ダスト", "アニメ", "呼吸", "ランダムなアニメーション",
            "コンパクトモード", "ホバー時にプレビュー", "Windows と同時に起動", "左へ移動", "右へ移動", "位置…", "自動", "タスクバー上", "自由な位置: ドラッグで移動", "ウィジェットの背景",
            "言語…", "Windows と同じ", "ウィジェットを再起動", "ウィジェットを閉じる",
            "すべて", "カテゴリなし", "指定なし", "G - 全年齢対象", "PG13 - 保護者の指導が必要", "R - 成人向け",
            "自動で切り替え…", "しない", "{0} 分ごと", "時間帯ごとのカテゴリ:", "朝", "昼", "夜", "深夜", "変更しない", "ショートカットキー…", "このキーは別のプログラムが使用しています:", "更新を確認", "最新バージョンです:", "新しいバージョンがあります。ページを開きますか？", "GitHub に接続できません。後でもう一度お試しください。" } },
        { "ko", new[] {
            "Wallpaper Engine이 설치되어 있지 않습니다", "이 파일을 읽을 수 없습니다. 수정하거나 삭제하세요:", "이 파일을 저장할 수 없습니다:",
            "배경화면 선택", "다음 배경화면", "이전 배경화면", "일시정지", "재개", "무작위 배경화면", "카테고리",
            "이 배경화면 분류…", "새 카테고리…", "카테고리 이름", "배경화면 다시 로드", "음소거", "창작마당 페이지", "배경화면 폴더",
            "Wallpaper Engine 열기", "애니메이션…", "애니메이션 없음", "모드 설정과 동일",
            "페이드", "원", "슬라이드", "확대", "잉크", "베기", "회전",
            "글리치", "하이퍼스페이스", "불태우기", "얼리기", "먼지", "아니메", "숨쉬기", "무작위 애니메이션",
            "컴팩트 모드", "마우스를 올리면 미리 보기", "Windows 시작 시 실행", "왼쪽으로 이동", "오른쪽으로 이동", "위치…", "자동", "작업 표시줄 위", "원하는 위치: 끌어서 이동", "위젯 배경",
            "언어…", "Windows와 동일", "위젯 다시 시작", "위젯 닫기",
            "모두", "카테고리 없음", "상관없음", "전체 이용가 - 전 연령", "12세 이용가 - 보호자 동반", "청소년 이용불가 - 성인",
            "자동으로 바꾸기…", "안 함", "{0}분마다", "시간대별 카테고리:", "아침", "낮", "저녁", "밤", "바꾸지 않음", "단축키…", "다른 프로그램이 이 키를 사용 중입니다:", "업데이트 확인", "최신 버전입니다:", "새 버전이 있습니다. 페이지를 열까요?", "GitHub에 연결할 수 없습니다. 나중에 다시 시도하세요." } }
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

class Wallpaper { public string Id, Title, Type, Project, Preview; public DateTime Written; public bool Own; }

static class Engine
{
    public static readonly string Dir = FindDir();
    static readonly string Exe = Path.Combine(Dir, "wallpaper64.exe");
    static readonly string Workshop = Path.GetFullPath(Path.Combine(Dir, @"..\..\workshop\content\431960"));
    static readonly string Own = Path.Combine(Dir, @"projects\myprojects"); // made in the editor or imported by the user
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

    static readonly Dictionary<string, string> levels = new Dictionary<string, string>();

    // The age rating from Wallpaper Engine; own wallpapers and presets may have none.
    public static string Level(string id)
    {
        string rating;
        levels.TryGetValue(id, out rating);
        return rating == "Mature" ? "Explicit" : rating == "Questionable" ? "Suggestive" : Categories.Plain;
    }

    static readonly Dictionary<string, Wallpaper> read = new Dictionary<string, Wallpaper>();

    public static List<Wallpaper> List()
    {
        var list = new List<Wallpaper>();
        foreach (var dir in new[] { Workshop, Own }.Where(Directory.Exists).SelectMany(d => Directory.GetDirectories(d)))
        {
            var project = Path.Combine(dir, "project.json");
            var written = File.GetLastWriteTimeUtc(project); // year 1601 when there is no such file
            if (written.Year < 1602) continue;
            Wallpaper known;
            if (read.TryGetValue(project, out known) && known.Written == written) { list.Add(known); continue; } // parsing all of them takes half a second with a thousand subscriptions
            try
            {
                var p = ReadJson(project);
                var id = Path.GetFileName(dir);
                var title = (Str(p, "title") ?? "").Replace('\r', ' ').Replace('\n', ' ').Trim();
                levels[id] = Str(p, "contentrating");
                list.Add(read[project] = new Wallpaper
                {
                    Written = written,
                    Id = id,
                    Own = Path.GetDirectoryName(dir) == Own,
                    Title = title == "" ? id : title,
                    Type = (Str(p, "type") ?? "preset").ToLowerInvariant(),
                    Project = project,
                    Preview = dir + "\\" + (Str(p, "preview") ?? "preview.jpg") // may hold characters that Path.Combine refuses
                });
            }
            catch (Exception) { } // one broken wallpaper must not hide the others
        }
        // the folder name is all the config tells, so of two with the same one the Workshop wallpaper stays
        return list.GroupBy(w => w.Id).Select(g => g.First()).OrderBy(w => w.Title, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    // Workshop id of the wallpaper on the first monitor; null while the config is being rewritten.
    // shortcut: only Monitor0 is read, extend when a second monitor appears.
    static DateTime readAt;
    static long readSize;
    static string readId;

    public static string CurrentId()
    {
        try
        {
            var info = new FileInfo(Path.Combine(Dir, "config.json"));
            if (readId != null && info.LastWriteTimeUtc == readAt && info.Length == readSize) return readId; // not rewritten since the last look
            // one entry per Windows user; stable sort, so the others stay as a fallback
            foreach (var user in ReadJson(info.FullName).OrderBy(u => !string.Equals(u.Key, Environment.UserName, StringComparison.OrdinalIgnoreCase)).Select(u => u.Value).OfType<Dictionary<string, object>>())
            {
                object o = user;
                foreach (var key in new[] { "general", "wallpaperconfig", "selectedwallpapers", "Monitor0", "file" })
                {
                    var d = o as Dictionary<string, object>;
                    if (d == null || !d.TryGetValue(key, out o)) { o = null; break; }
                }
                if (o is string) { readAt = info.LastWriteTimeUtc; readSize = info.Length; return readId = Path.GetFileName(Path.GetDirectoryName((string)o)); }
            }
        }
        catch (Exception) { }
        return null;
    }

    public static void Control(string args)
    {
        Start(new ProcessStartInfo(Exe, "-control " + args) { UseShellExecute = false });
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

    public static void OpenApp() { Start(new ProcessStartInfo(Exe)); }

    // Wallpaper Engine is missing during a Steam update and a folder may be gone: then the click does nothing.
    public static void Start(ProcessStartInfo what)
    {
        try { using (Process.Start(what)) { } }
        catch (System.ComponentModel.Win32Exception) { }
    }

    public static int Step(int index, int delta, int count) { return ((index + delta) % count + count) % count; }
}

// categories.json next to the exe: category name -> workshop ids.
static class Categories
{
    public const string None = "*", Plain = "Ordinary";
    public static readonly string[] Ratings = { Plain, "Suggestive", "Explicit" }; // stored only where the user disagrees with Wallpaper Engine
    static readonly string[] Labels = { "G - All ages", "PG13 - Parental guidance", "R - Mature" }; // the names Wallpaper Engine shows
    public static string Label(string rating) { return Text.T(Labels[Array.IndexOf(Ratings, rating)]); }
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
        foreach (var name in m.Keys.Union(Ratings).ToList()) if (!m.ContainsKey(name) || m[name] == null) m[name] = new List<string>();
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

    public static string RatingOf(string id) { return Ratings.LastOrDefault(n => Has(n, id)) ?? Engine.Level(id); }

    public static void Rate(string rating, string id)
    {
        foreach (var name in Ratings) map[name].Remove(id);
        if (rating != Engine.Level(id)) map[rating].Add(id);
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
        // A cover that still waits holds the last good picture; the desktop under it may show the background of Windows.
        var old = current != null && current.after.Source == null ? (BitmapSource)current.before.Source : null;
        if (current != null) current.Close();
        var desktop = Desktop();
        if (desktop == IntPtr.Zero) old = null; else if (old == null) old = Shot(desktop);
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
            SetWindowLong(h, -20, GetWindowLong(h, -20) | 0x080800A0); // no focus, not in Alt+Tab, clicks go through, can be faded
            SetLayeredWindowAttributes(h, 0, 255, 2);
            SetProp(h, "NonRudeHWND", new IntPtr(1)); // the taskbar must not take it for a full-screen program
            SetWindowPos(h, new IntPtr(1), -32000, -32000, area.Width, area.Height, 0x10);
        };
        Closed += (s, e) => { poll.Stop(); if (current == this) current = null; };

        var clock = new Stopwatch();
        var last = Sample(old);
        byte[] windows = null;
        long changedAt = -1, seenAt = 0;
        ContentRendered += (s, e) =>
        {
            // Right above the desktop: "Show desktop" lifts it over other windows, so the bottom is not enough.
            SetWindowPos(new WindowInteropHelper(this).Handle, GetWindow(desktop, 3), area.X, area.Y, area.Width, area.Height, 0x10);
            open();
            if (Blend.Has(kind) && Blend.Shader(kind) == null) kind = "Fade";
            windows = WindowsBackground(area.Width, area.Height);
            clock.Start();
            poll.Start();
        };
        poll.Tick += (s, e) =>
        {
            // The new wallpaper shows as a jump in the picture. If both look alike, trust the config and wait a little.
            var now = Shot(desktop);
            var sample = now == null ? null : Sample(now);
            // While Wallpaper Engine changes its window, the background of Windows or a single colour shows for up to a second, with a web wallpaper for three.
            if (now != null) seenAt = clock.ElapsedMilliseconds;
            if (clock.ElapsedMilliseconds < 6000 && (now == null ? clock.ElapsedMilliseconds - seenAt < 3000 : windows != null && Difference(windows, sample) < 15)) return;
            if (now == null) { Close(); return; }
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
        main.Completed += (s, e) => Vanish();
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
            RenderOptions.SetEdgeMode(grid, EdgeMode.Aliased); // smoothed edges would show as a dark line between the two pictures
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
            blend.BeginAnimation(Blend.ProgressProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(Blend.Length(kind))));
            // Some effects show only the new picture well before their end: melt from there, or the wallpaper seems to hang.
            var tail = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(Blend.Length(kind) * Blend.Done(kind)) };
            tail.Tick += (s, e) => { tail.Stop(); Vanish(); };
            Closed += (s, e) => tail.Stop();
            tail.Start();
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

    // The picture is a still and the wallpaper under it has moved on, so they melt into each other.
    void Vanish()
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        var clock = Stopwatch.StartNew();
        var fade = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(10) };
        fade.Tick += (s, e) =>
        {
            var left = 1 - clock.ElapsedMilliseconds / 250.0;
            if (left > 0) SetLayeredWindowAttributes(hwnd, 0, (byte)(255 * left), 2);
            else { fade.Stop(); Close(); }
        };
        Closed += (s, e) => fade.Stop();
        fade.Start();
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

    // What Windows itself shows when nothing covers it; null when it is one colour or unknown.
    // shortcut: assumes the usual "Fill" position; with another one that background may be taken for the new wallpaper.
    static byte[] WindowsBackground(int w, int h)
    {
        try
        {
            var path = new StringBuilder(1024);
            if (!SystemParametersInfo(0x73, path.Capacity, path, 0) || !File.Exists(path.ToString())) return null;
            using (var file = System.Drawing.Image.FromFile(path.ToString()))
            using (var fit = new System.Drawing.Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppRgb))
            {
                using (var g = System.Drawing.Graphics.FromImage(fit))
                {
                    var k = Math.Max((float)w / file.Width, (float)h / file.Height);
                    g.DrawImage(file, (w - file.Width * k) / 2, (h - file.Height * k) / 2, file.Width * k, file.Height * k);
                }
                var bits = fit.LockBits(new System.Drawing.Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, fit.PixelFormat);
                try { return Sample(BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgr32, null, bits.Scan0, bits.Stride * h, bits.Stride)); }
                finally { fit.UnlockBits(bits); }
            }
        }
        catch (Exception e) { if (e is OutOfMemoryException || e is ArgumentException || e is IOException || e is ExternalException) return null; throw; } // not a readable picture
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
    [DllImport("user32.dll")] static extern bool SetLayeredWindowAttributes(IntPtr h, uint key, byte alpha, uint flags);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool SystemParametersInfo(uint what, int size, StringBuilder value, uint flags);
}

// Animations drawn by the graphics card: each is a function draw() in HLSL that turns picture A into picture B while p goes from 0 to 1.
class Blend : ShaderEffect
{
    const string Common = @"
sampler2D a : register(s0); sampler2D b : register(s1); float p : register(c0); float wide : register(c1);
float3 A(float2 q) { return tex2Dlod(a, float4(1 - abs(1 - abs(q)), 0, 0)).rgb; } // mirrored past the edges
float3 B(float2 q) { return tex2Dlod(b, float4(1 - abs(1 - abs(q)), 0, 0)).rgb; }
float hash(float2 q) { float3 h = frac(q.xyx * .1031 + .37); h += dot(h, h.yzx + 33.33); return frac((h.x + h.y) * h.z); } // no sin(), and not 0 for cell 0: rounding would show as stripes
float noise(float2 q)
{
    float2 i = floor(q), f = frac(q); f = f * f * (3 - 2 * f);
    return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x), lerp(hash(i + float2(0, 1)), hash(i + 1), f.x), f.y);
}
float cloud(float2 q) { return noise(q) * .5 + noise(q * 2.1 + 7) * .27 + noise(q * 4.3 + 3) * .15 + noise(q * 8.7) * .08; }
float3 draw(float2 uv, float2 c, float s);
float4 main(float2 uv : TEXCOORD) : COLOR { return float4(saturate(draw(uv, (uv - .5) * float2(wide, 1), sin(p * 3.14159))), 1); }
";

    static readonly Dictionary<string, string> Code = new Dictionary<string, string>
    {
        { "Ink", @"
// x, y (centred coordinates), start time, size
static const float4 DROP[5] = { float4(-.38, -.12, 0, 1), float4(.42, .18, .07, .9), float4(.02, .3, .14, .8), float4(.55, -.3, .2, 1), float4(-.6, .32, .26, .9) };
float3 draw(float2 uv, float2 c, float s)
{
    // paper: wide blotches and fine fibres, so the wet edge is uneven and feathery
    float n1 = cloud(c * 3 + 11), n2 = noise(c * 16 + 3), fib = noise(c * 70) - .5;
    float e = 0, e2 = 0;
    for (int i = 0; i < 5; i++)
    {
        float2 v = c - DROP[i].xy; float L = length(v) + 1e-4;
        float f = noise(v / L * 11 + n2 * 1.3 + i * 13 + 20); // fingers that run outwards from the drop; n2 bends and splits them
        float tt = max(p - DROP[i].z, 0), t = saturate(tt * 4), r = DROP[i].w * (.22 * t * (2 - t) + 1.7 * tt * tt); // a quick blot, then it creeps on
        float k = saturate(tt * 30), q = r * (.8 + n1 * .4) - L;
        e += k * exp(45 * (q + r * f * f * f * .45 * smoothstep(.3, .6, n1))); // soft union: the drops flow together
        e2 += k * exp(45 * q);                  // the same without fingers, for the drying
    }
    float m = log(e + 1e-6) / 45 + (n2 - .5) * .04 + smoothstep(.6, .95, p), m2 = log(e2 + 1e-6) / 45 + smoothstep(.6, .95, p); // m > 0 inside the ink
    // small splashes next to the wet edge
    float2 g = c * 26, id = floor(g);
    float sp = step(.82, hash(id + 40)) * smoothstep(-.09, -.05, m) * step(length(frac(g) - .3 - .4 * float2(hash(id), hash(id + 7))), .04 + .1 * hash(id + 19));
    float wash = smoothstep(-.06, .004, m + fib * .02); wash *= wash; // thin grey ink that runs ahead in the fibres
    float core = max(smoothstep(-.004, .008, m + fib * .012), sp);
    float rim = smoothstep(.05, 0, m);                               // pigment gathers at the border
    float dry = smoothstep(.03, .17, m2 - n2 * .05);                   // the picture comes out where the ink is oldest
    float3 o = B(uv), old = A(uv), mono = dot(o, float3(.3, .59, .11)) * float3(.8, .85, 1);
    float3 under = lerp(mono * (.45 + .5 * dry), o, smoothstep(.22, .75, m2 - n1 * .1)); // grey where still damp, colour further inside
    float3 black = float3(.015, .017, .03) + (float3(.05, .055, .075) + old * .1 * n1) * (1 - rim); // the middle is a little thinner than the border
    float3 r3 = lerp(old * (1 - wash * .7), lerp(black, under, dry), core);
    return lerp(r3, o, smoothstep(.88, 1, p));
}
" },
        { "Slash", @"
// Slash: 6 slanted strips; each lifts to the viewer, flips around its long axis (A front, B back) and settles.
// One ray per pixel is cut with the rotated plane of the 3 nearest strips; the two nearest hits are layered.
static const float F = 2.2, SW = .34, LIFT = .22; // eye distance, strip width, lift
float3 draw(float2 uv, float2 c, float s)
{
    float2 n = normalize(float2(1, .32)), ax = float2(-n.y, n.x);
    float d = dot(c, n), k0 = floor(d / SW), t1 = 1e3, t2 = 1e3, a1 = 0, a2 = 0, sh = 0, s1 = 0;
    float3 c1 = 0, c2 = 0;
    for (int i = -1; i < 2; i++)
    {
        float k = clamp(k0 + i, -3, 2), dk = (k + .5) * SW, q = saturate((p - (k + 3) * .088) / .56); // staggered local time
        float e = saturate((q - .12) / .76); e = e * e * e * (e * (e * 6 - 15) + 10);
        float L = LIFT * smoothstep(0, .4, q) * (1 - smoothstep(.6, 1, q)), m = 1 - L / F, sn, cs; sincos(3.14159265 * e, sn, cs);
        float den = F * cs - d * sn; den = abs(den) < 1e-4 ? 1e-4 : den;
        float t = m * (F * cs - dk * sn) / den;                        // ray (c, F) * t from the eye; the strip lifts along its own ray, so it only grows
        float v = (d * t - dk * m) * cs + (F * (t - 1) + L) * sn, w = .0011 * t * F / abs(den);
        float al = saturate((SW * .5 - abs(v)) / w + 1) * step(0, t) * smoothstep(0, .05, abs(den)); // one pixel wider than the strip: no seam at rest
        float2 g = n * (dk + (den > 0 ? v : -v)) + ax * dot(c, ax) * t;
        g = g / float2(wide, 1) + .5;
        float3 col = den > 0 ? A(g) : B(g);
        float edge = smoothstep(SW * .5 - .004 - w, SW * .5, abs(v)) * sn;
        float gl = exp(-pow(v / SW - cs * .6, 2) * 30) * sn * sn;     // a sheen that runs across the strip as it turns
        col = col * (.38 + .62 * abs(cs) + .3 * gl) + float3(1, .96, .88) * (edge * .55 + gl * .07);
        float sd = (1 - smoothstep(-.015, .02 + L * .35, abs(d - dk - L * .2) - SW * .5 * abs(cs))) * smoothstep(0, .05, L);
        sh = max(sh, sd); s1 = max(s1, sd * (1 - al));                 // s1: shadow that falls beside the strip, on its neighbours
        t = al > 0 ? t : 1e3;                                          // a miss must not take a layer
        if (t < t1) { t2 = t1; c2 = c1; a2 = a1; t1 = t; c1 = col; a1 = al; }
        else if (t < t2) { t2 = t; c2 = col; a2 = al; }
    }
    float3 bg = (float3(.035, .045, .075) * (1.3 - dot(c, c)) + float3(.05, .04, .07) * s * exp(-dot(c, c) * 4)) * (1 - .8 * sh);
    return lerp(lerp(bg, c2, a2), c1, a1) * (1 - .4 * s1 * max(a1, a2));
}
" },
        { "Whip", @"
// Whip: the picture, in 5 horizontal slices, pulls back and spins 540 degrees around the vertical axis (A front, B back).
// One ray per pixel is cut with the rotated plane of each slice; 6 moments in time are averaged for motion blur.
static const float F = 1.8, NS = 5;
float spin(float t, float j) { float x = saturate((t - .1 - j * .008) / .72); return 9.424778 * x * x * x * (x * (x * 6 - 15) + 10); }
// plane turned by g, pushed back by z: xy = point on it, z = ray length (1 = screen), w = facing
float4 hit(float2 c, float g, float z)
{
    float sn, cs; sincos(g, sn, cs);
    float den = c.x * sn + F * cs; den = abs(den) < 1e-4 ? 1e-4 : den;
    float t = (F + z) * cs / den;
    return float4(c.x * t * cs - (F * (t - 1) - z) * sn, c.y * t, t, den);
}
// colour (rgb) and cover (a) of slice j for that hit
float4 slice(float4 h, float j)
{
    float w = .0015 * h.z, y = h.y - (j + .5) / NS + .5;
    float2 q = float2((h.w > 0 ? h.x : -h.x) / wide + .5, h.y + .5);
    float al = saturate((wide * .5 - abs(h.x)) / w + 1) * saturate((.5 / NS - abs(y)) / w + 1) * step(0, h.z);
    return float4((h.w > 0 ? A(q) : B(q)) * lerp(.3, 1, saturate(abs(h.w) / F)), al);
}
float3 draw(float2 uv, float2 c, float s)
{
    float x = saturate((p - .66) / .34), back = 1 + 2.2 * pow(x - 1, 3) + 1.2 * pow(x - 1, 2); // comes forward a bit too far, then settles
    float z = 1.0 * (smoothstep(0, .3, p) - back * step(.66, p));
    float jb = clamp(floor((c.y * (F + z) / F + .5) * NS), 0, NS - 1), tb = 1e3, yb = 0;
    for (int j = 0; j < NS; j++) // the nearest slice that the ray meets now
    {
        float4 h = hit(c, spin(p, j), z); float y = h.y - (j + .5) / NS + .5;
        if (abs(h.x) < wide * .5 && abs(y) < .5 / NS && h.z > 0 && h.z < tb) { tb = h.z; jb = j; yb = y; }
    }
    float j2 = clamp(jb + (yb < 0 ? -1 : 1), 0, NS - 1), k = hash(uv * 1024) - 3; // its neighbour; k scatters the moments
    float g1 = spin(p, jb), d1 = spin(p + .009, jb) - g1, g2 = spin(p, j2), d2 = spin(p + .009, j2) - g2;
    float3 bg = float3(.03, .04, .07) * (1.25 - dot(c, c)) + float3(.05, .04, .08) * exp(-dot(c, c) * 5) * s, r = 0;
    for (int i = 0; i < 6; i++)
    {
        float f = (i + k) / 6;
        float4 m = slice(hit(c, g1 + d1 * f, z), jb), o = slice(hit(c, g2 + d2 * f, z), j2);
        r += lerp(lerp(bg, o.rgb, o.a), m.rgb, m.a);
    }
    return r / 6;
}
" },
        { "Glitch", @"
float3 draw(float2 uv, float2 c, float s)
{
    float t = floor(p * 20), pt = (t + .5) / 20, m = saturate(s * 4); // time in steps; m closes the effect at both ends
    float band = floor(noise(float2(uv.y * 7 + t * 3.7, t)) * 9), hb = hash(float2(band, t)); // bands of uneven height, new every step
    float f = lerp(-.32, 1.32, pt * (.45 + pt * (1.65 - 1.1 * pt))) + (hb - .5) * .16; // the front, ragged per band
    float d = uv.x - f, g = m * saturate(1 - abs(d) / .34), far = m * saturate(1 - d / .8) * step(0, d); // g: near the front, far: before it
    float2 q = uv;
    // displaced blocks near the front, a slight shake of some bands before it
    float2 cell = floor(uv * float2(4, 17) + hash(float2(t, 3)) * 2); float hc = hash(cell + t * 1.3);
    q.x += (hc - .5) * .12 * step(1 - .3 * g, hash(cell + t * 2.1 + 5)) + (hb - .5) * .03 * far * step(.6, hb);
    // pixel sort: each row holds the colour found at an anchor line and drags it forward; bright colours run further
    float row = floor(uv.y * 360), w = .1 + .16 * frac(hb * 13), off = frac(hb * 7);
    float xa = (floor(q.x / w + off) - off) * w, side = step(xa, f); // side: new picture behind the front, old one before it
    float lum = dot(lerp(A(float2(xa, uv.y)), B(float2(xa, uv.y)), side), float3(.3, .6, .1));
    float len = m * smoothstep(1 - g, 1.6 - g, lum + .25) * (.25 + .75 * hash(float2(row, t))) * (.4 + .6 * noise(float2(row * .06, t)));
    float k = (q.x - xa) / w, in_streak = step(k, len) * step(.1, len); // no stubs
    q.x = lerp(q.x, xa, in_streak); side = step(q.x, f);
    float e = (.004 + .014 * frac(hb * 23)) * g * (1 - in_streak); // RGB split
    float2 o = float2(e, 0);
    float3 r = lerp(float3(A(q + o).r, A(q).g, A(q - o).b), float3(B(q + o).r, B(q).g, B(q - o).b), side);
    r *= 1 + in_streak * (.18 - .3 * k / max(len, .01)); // streak: bright at the anchor, fading to its tip
    float line_ = step(.988, hash(float2(floor(uv.y * 270), t + 40))) * max(g, far * .5); // a few thin scan lines
    return r + line_ * float3(.1, .22, .25);
}
" },
        { "Hyperspace", @"
// one star layer: n rays round the centre, each ray carries one streak that runs outward and grows with the speed v
float3 stars(float ang, float l, float n, float seed, float T, float v)
{
    float a = ang * n, id = floor(a), h = hash(float2(id, seed)), r = frac(h + T), head = r * r * 1.3;
    float tail = head * (1 - .08 - .6 * v);
    float along = smoothstep(tail, head, l) * smoothstep(head + .004, head, l) * smoothstep(0, .2, r);
    float d = abs(frac(a) - .5) / n * 6.2832 * l; // distance to the ray in screen units: same thin width at every radius
    float across = smoothstep(.0014, .0003, d) + .22 * smoothstep(.006, 0, d);
    return along * across * step(.4, frac(h * 17)) * (.35 + .65 * frac(h * 29)) * smoothstep(.05, .22, l) * lerp(float3(.55, .75, 1), float3(.85, .6, 1), frac(h * 5));
}
float3 draw(float2 uv, float2 c, float s)
{
    float l = length(c), v = s * s, u = 1 - p, ang = atan2(c.y, c.x) / 6.2832;
    float ka = saturate(p * 1.9), kb = saturate(u * 1.9); ka *= ka * .92; kb *= kb * .92; // blur length of the old and the new picture
    float za = 1 - .72 * ka; // old picture flies past
    float zb = 1 + 2.6 * u * u * u - .014 * sin(3.14159 * saturate(u * 3.5)); // new one comes from far and settles softly
    float m = smoothstep(.4, .6, p), j = hash(uv * float2(1531, 977)); // j: a different start per pixel hides the copies
    float3 ra = 0, rb = 0; float sum = 0;
    for (int i = 0; i < 18; i++)
    {
        float t = (i + j) / 18.0, w = 1 - .75 * t;
        ra += A(.5 + (uv - .5) * za * (1 - ka * t)) * w; rb += B(.5 + (uv - .5) * zb * (1 - kb * t)) * w; sum += w;
    }
    float3 r = lerp(ra, rb, m) / sum;
    r *= 1 - v * (.3 + .35 * smoothstep(.8, .1, l)); // the picture sinks into the dark tunnel, so stars and glow can shine
    float T = p * p * (3 - 2 * p) * 1.4;
    float3 st = stars(ang, l, 70, 1, T, v) + stars(ang, l, 120, 2, T * 1.7 + .3, v) * .8 + stars(ang, l, 190, 3, T * 2.6 + .6, v) * .6;
    float glow = exp(-l * 7) * v * 1.1 + v * v * v * exp(-l * 2.2) * .7;
    float3 g = saturate(st * v * 1.8 + glow * float3(.72, .84, 1.1));
    return r + g * (1 - r * .8); // screen-like blend: bright parts of the picture do not burn out
}
" },
        { "Burn", @"
// burn time of a point: distance to the nearest of four ignition points plus ragged noise
float field(float2 q)
{
    float d = min(min(length(q - float2(-.5, .3)), length(q - float2(.52, .36))), min(length(q - float2(.1, -.22)), length(q - float2(-.7, -.34))));
    q += float2(2, 1); // keep noise cells away from id 0, where the hash rounds badly
    return d + noise(q * 3.1) * .34 + noise(q * 9.3) * .12 + noise(q * 29) * .035;
}
float3 draw(float2 uv, float2 c, float s)
{
    float2 k = c + float2(2, 1), kr = float2(k.x * .8 + k.y * .6, k.y * .8 - k.x * .6 + 3) * 44, ei = floor(kr);
    float t = p * (.9 + .4 * p) + .08, tt = p * 13, on = saturate(p * 10) * saturate((1 - p) * 5);
    float m = t - field(c);
    // flames: look down by a flickering height; fire is where the front lies between here and there
    float h = noise(float2(k.x * 11, k.y * 5 + tt * 1.3)) * noise(float2(k.x * 31, k.y * 11 + tt * 2.2));
    float mf = t - field(c + float2((noise(float2(k.x * 7, k.y * 7 + tt)) - .5) * .05, h * .3 + .004));
    float fl = saturate(mf * 22) * smoothstep(.012, -.012, m);
    // old picture: sepia, then char towards the edge
    float3 a = A(uv), bb = B(uv);
    a = lerp(a, dot(a, .333) * float3(.8, .5, .24), smoothstep(-.2, -.06, m)) * (1 - .96 * smoothstep(-.09, -.008, m));
    a += .09 * smoothstep(-.45, -.15, m) * smoothstep(-.05, -.15, m) * noise(float2(k.x * 5, k.y * 4 + tt * .6)); // thin smoke
    // new picture: sooty near the edge, embers that die out
    float em = smoothstep(.34, 0, length(frac(kr) - .5 - (float2(hash(ei), hash(ei + 5)) - .5) * .6)) * saturate(hash(ei + 11) * 2.5 - 1) * (.35 + noise(k * 13 + tt * .7));
    em *= em * exp(-m * (2.5 + 7 * hash(ei + 3)));
    bb = bb * (1 - .6 * exp(-m * 8)) + float3(1, .27, .03) * em * 3 + float3(.8, .2, .02) * noise(k * 21) * exp(-m * 9) * .5 + float3(.5, .06, 0) * exp(-m * 14) * .5;
    float3 r = m > 0 ? bb : a;
    float flick = .75 + .5 * noise(float2(k.x * 14, k.y * 10 + tt * 1.7)), g = abs(m);
    r += flick * (float3(1, .36, .05) * exp(-g * 34) * 1.3 + float3(1, .9, .55) * exp(-g * 150) + float3(.8, .14, .02) * exp(-g * 12) * .22);
    r += fl * lerp(float3(.9, .12, 0), float3(1, .8, .3), saturate(mf * 9)) * 1.5;
    // sparks: rising cells, a few lit, near the front only
    float2 sg = float2(k.x * 26 + tt * .5 + sin(c.y * 9 + tt) * .4, k.y * 26 + tt * 2.6), id = floor(sg);
    float sd = length(frac(sg) - .5 - (float2(hash(id), hash(id + 19)) - .5) * .7);
    r += float3(1, .6, .2) * smoothstep(.1, .02, sd) * step(.72, hash(id + 7)) * exp(-abs(m + .1) * 11) * 2;
    return lerp(m > 0 ? B(uv) : A(uv), r, on);
}
" },
        { "Freeze", @"
// one fan of frost feathers. d = offset from the apex of the fan (off screen), n = stems per radian.
// angle and log(radius) make a map that keeps angles: stems are the rays, barbs rise from them at 60 degrees and taper, short side barbs on those.
// x = the crystal lines, y = the soft body of the feather
float2 fern(float2 d, float n)
{
    float2 q = float2(atan2(d.y, d.x), log(length(d))) * n + 40;
    float lane = floor(q.x), hl = hash(float2(lane, 9)), u = abs(frac(q.x) - .5 - (hl - .5) * .3), w = (q.y + hl * 7 - u * .6) * 9, hb = hash(float2(lane, floor(w)));
    float wf = abs(frac(w) - .5), len = (.16 + .3 * noise(float2(lane * 3.7, floor(w) * .09))) * (.55 + .45 * hb) * smoothstep(.0, .25, hl);
    float t = saturate(1 - u / len), ts = smoothstep(0, .45, t), f2 = abs(frac((u * 9 - wf * .58) * 3.5) - .5);
    return float2(max(smoothstep(.015, 0, u) * smoothstep(.55, .9, hl) * saturate(len * 12 - 1), max(smoothstep(.09 * t + .02, 0, wf), smoothstep(.3, 0, f2) * smoothstep(.45, .1, wf) * .55) * ts), t);
}
float3 draw(float2 uv, float2 c, float s)
{
    float2 k = c + float2(2, 1); float lo = noise(k * 2.3), gr = noise(k * 23);
    float2 d = c + (float2(noise(k * 3.1), lo) - .5) * .05; // only a slight bend
    float2 F = lerp(fern(d + float2(1.3, -.75), 6), fern(float2(1.35 - d.x, d.y + .5), 9) * .9, smoothstep(.42, .58, noise(k * 1.6 + 3)));
    float edge = min(min(uv.x, 1 - uv.x) * wide, min(uv.y, 1 - uv.y)), x1 = saturate(p / .45), x2 = saturate((p - .56) / .44), rim = 1 - smoothstep(0, .5, edge);
    F.x *= (.45 + .9 * gr) * (.55 + .45 * rim);
    float g = x1 * (1.12 - .12 * x1) * (1.1 + F.y * .2) - edge - lo * .35;               // frost front, feathers lead
    float mm = 1.75 * x2 * (.6 + .4 * x2) - length(c) - lo * .45 - gr * .08 - F.y * .18; // thaw front, feathers last
    float ice = smoothstep(0, .12, g) * smoothstep(.02, -.12, mm), water = smoothstep(-.1, .0, mm) * smoothstep(.14, .02, mm);
    float2 o = (float2(gr, noise(k * 23 + 9)) - .5) * (.012 * ice + .014 * water) + F.x * ice * .006, e = float2(.006, 0) * ice;
    float2 q = uv + o; float mixv = smoothstep(.44, .6, p);
    // haze: dense at the rim, thin in the middle, grainy, and thickest while the pictures change
    float fog = ice * saturate(.34 + .3 * rim + .22 * F.y + (noise(k * 190) - .5) * .16 + .3 * smoothstep(.3, .45, p) * smoothstep(.72, .6, p));
    float3 r = lerp(A(q + e) + A(q - e) + A(q + e.yx) + A(q - e.yx), B(q + e) + B(q - e) + B(q + e.yx) + B(q - e.yx), mixv) * .25;
    r = lerp(r, dot(r, .333) * .3 + float3(.6, .72, .84), fog) + ice * F.x * float3(.7, .87, 1) * .5;
    r += ice * pow(F.x, 3) * smoothstep(.55, .85, noise(k * 9 + p * 3)) * .6;  // glints
    return r * (1 - .1 * water) + exp(-abs(mm) * 45) * saturate(x2 * 20) * .06;
}
" },
        { "Dust", @"
// Dust: a wavy front runs right to left; behind it the picture breaks into grains (5 rotated cell layers,
// each looked up backwards along the wind) that fly right and up, shrink and fade over the new picture.
static const float LIFE = .36, SLOPE = .7;
float3 draw(float2 uv, float2 c, float s)
{
    float T = lerp(p, p * p, .55) * (SLOPE + .21 + LIFE + .62 * SLOPE / wide);
    // age of a grain that did not move: under 0 = still solid, 1 = gone
    float a0 = (T - (1 - uv.x) * SLOPE - .14 * noise(c * 1.8 + 5) - .06 * noise(c * 6.1) - .005) / LIFE;
    float2 tu = float2(noise(c * 2.7 - float2(p * 3, 0)), noise(c * 2.7 + float2(17 - p * 3, 9))) - .5; // turbulence
    float3 warm = float3(1, .72, .4) * exp(-a0 * a0 * 60) * .22 * s;
    float3 col = B(uv) * (1 - .3 * saturate(a0 * 4) * saturate(1.15 - a0)); // soft shadow of the cloud
    for (int i = 0; i < 5; i++)
    {
        float k = i / 4.0, L = lerp(.14, .6, k), S = lerp(150, 62, k), an = i * 1.13 + .4;
        float a = saturate(a0 / (1 + L * SLOPE / LIFE / wide)); // age at the place the grain came from
        float2 o = c - float2(1, -.28 - .1 * k) * L * a * (.6 + .4 * a) / 1.0 - tu * a * a * (.1 + .14 * k);
        float2 rx = float2(cos(an), sin(an)), g = float2(dot(o, rx), dot(o, float2(-rx.y, rx.x))) * S + i * 37.7;
        float2 cell = floor(g), f = g - cell;
        float h = hash(cell), h2 = hash(cell + 71.3), open = saturate(a * 7);
        float r0 = .06 + .22 * h * h, r = lerp(.75, r0, open) * saturate((1 - a * lerp(3.6, 1, h2)) * 2.5);
        float2 d = .5 + (float2(h2, frac(h * 57.3 + h2 * 13.7)) - .5) * (1 - 2 * r0) * open - f; // to the centre of the grain
        float al = saturate((r - length(d)) / (r * .4 + .001));
        float2 q = o + (d.x * rx + d.y * float2(-rx.y, rx.x)) / S * open; // grain takes the colour of its centre
        col = lerp(col, A(q / float2(wide, 1) + .5) * (1 - .25 * open * (1 - k) * h2) + warm, al);
    }
    return a0 > 0 ? col : A(uv) + warm;
}
" },
        { "Anime", @"
static const float3 LW = float3(.3, .59, .11);
float lum(float2 q) { return dot(B(q), LW); }
float edge(float2 q, float r) // Sobel on the brightness of B, r = reach in pixels of a 1080 line screen
{
    float3 d = float3(r / (1080 * wide), r / 1080, 0);
    float tl = lum(q - d.xy), tr = lum(q + float2(d.x, -d.y)), bl = lum(q + float2(-d.x, d.y)), br = lum(q + d.xy);
    float gx = tr + br - tl - bl + 2 * (lum(q + d.xz) - lum(q - d.xz)), gy = bl + br - tl - tr + 2 * (lum(q + d.zy) - lum(q - d.zy));
    return length(float2(gx, gy));
}
float3 draw(float2 uv, float2 c, float s)
{
    // d = when the hand reaches this place (0..1): from top left, with an organic border
    float d = cloud(c * 2.2 + 5) * .55 + (uv.x + uv.y) * .22;
    float streak = noise(float2(c.x + c.y, c.x - c.y) * float2(3, 50)); // strokes come one after another
    float grain = noise(c * 420);
    float fPaper = max(smoothstep(0, .05, p - d * .24), .4 * smoothstep(0, .12, p)); // the whole picture bleaches a little first
    float fSketch = smoothstep(0, .06, p - .08 - d * .24 - streak * .09);
    float fInk = smoothstep(0, .06, p - .31 - d * .24 - streak * .03);
    float fFull = smoothstep(0, .08, p - .68 - d * .24);
    float2 j = (float2(noise(c * 30), noise(c * 30 + 50)) - .5) * .005; // shaky hand
    float es = edge(uv + j, 2.2), ei = edge(uv, 1.3);
    float3 o = B(uv);
    // cel colour: slightly blurred B, brightness in 4 soft steps, more saturation
    float2 k = 3 / float2(1080 * wide, 1080);
    float3 m = (o + B(uv + k) + B(uv - k) + B(uv + float2(k.x, -k.y)) + B(uv + float2(-k.x, k.y))) * .2;
    float l = dot(m, LW), q = l * 4, ql = (floor(q) + smoothstep(.35, .65, frac(q)) + .35) / 4.4;
    float3 cel = m * (ql / max(l, .03)); cel = lerp(dot(cel, LW), cel, 1.2);
    float fCol = smoothstep(0, .035, p - .44 - d * .24 - ql * .08); // dark areas are painted first, area by area
    float3 paper = float3(.96, .94, .89) - grain * .035;
    float3 r = lerp(A(uv), paper, fPaper);
    r = lerp(r, float3(.22, .42, .85), smoothstep(.07, .3, es) * fSketch * (1 - fInk * .8) * (.55 + .45 * grain));
    r = lerp(r, cel * (1 - fCol * (1 - fCol)), fCol); // darker wet border of the paint
    r = lerp(r, float3(.07, .06, .1), smoothstep(.16, .42, ei) * fInk);
    return lerp(r, o, fFull);
}
" },
        { "Breathe", @"
// Breathe: the old picture drains to one calm tone under a passing wave of light, melts (blur + slow flow)
// into the colours of the new one, which then condenses and gets sharp. One slow zoom in and out.
float3 draw(float2 uv, float2 c, float s)
{
    float e = smoothstep(.28, .72, p), R = .05 * s * sqrt(s);
    float2 fl = (float2(noise(c * 1.7 + p), noise(c * 1.7 + 31 - p)) - .5) * .05 * s * s;
    float2 q = (uv - .5) * (1 - .04 * s) + .5 + fl * float2(1 / wide, 1);
    // 20 samples on a golden-angle spiral, turned by a different angle in each pixel: copies become fine dither
    float an = hash(uv * float2(1913, 1079)) * 6.2832;
    float2 rx = float2(cos(an), sin(an)) * R, ry = float2(-rx.y, rx.x);
    float3 u = 0, v = 0;
    for (int i = 0; i < 20; i++)
    {
        float g = i * 2.39996, r = sqrt((i + .5) / 20);
        float2 o = (rx * (cos(g) * r) + ry * (sin(g) * r)) * float2(1 / wide, 1);
        u += A(q + o); v += B(q + o);
    }
    float3 col = lerp(u, v, e) / 20;
    float drain = .7 * smoothstep(0, .4, p) * (1 - smoothstep(.45, .85, p));
    col = lerp(col, dot(col, float3(.3, .59, .11)) * float3(.88, .96, 1.12) * 1.06 + .03, drain);
    float d = dot(c, float2(.93, .37)) - lerp(-1.3, 1.3, p); // wave of light
    float w = exp(-d * d * 4) * s;
    return col * (1 + .06 * s + .2 * w) + float3(1, .96, .88) * w * .1;
}
" },
    };
    static readonly Dictionary<string, int> Lengths = new Dictionary<string, int> { { "Ink", 1700 }, { "Slash", 1300 }, { "Whip", 1500 }, { "Glitch", 1100 }, { "Hyperspace", 1500 }, { "Burn", 2200 }, { "Freeze", 2400 }, { "Dust", 2200 }, { "Anime", 2300 }, { "Breathe", 1600 } }; // ms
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
    public static int Length(string kind) { return Lengths[kind]; }
    public static double Done(string kind) { return kind == "Ink" ? .74 : kind == "Dust" ? .87 : kind == "Anime" ? .91 : 1; } // measured share of Length

    // null when this computer cannot draw it
    public static PixelShader Shader(string kind)
    {
        PixelShader shader;
        if (ready.TryGetValue(kind, out shader)) return shader;
        try
        {
            if (RenderCapability.IsPixelShaderVersionSupported(3, 0))
            {
                var text = Encoding.ASCII.GetBytes(Common + Code[kind]);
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
        { "uk", "#0057B7 M0,0 30,0 30,20 0,20Z|#FFD700 M0,10 30,10 30,20 0,20Z" },
        { "ru", "#FFFFFF M0,0 30,0 30,20 0,20Z|#0039A6 M0,6.67 30,6.67 30,20 0,20Z|#D52B1E M0,13.33 30,13.33 30,20 0,20Z" },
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

// One background under the widget and a dock that has none: behind the taskbar, over everything else.
class Shelf : Window
{
    readonly Border glass = new Border { CornerRadius = new CornerRadius(22), BorderThickness = new Thickness(1) };
    readonly Grid part = new Grid(); // the glass at rest; it grows out of it
    IntPtr hwnd;
    bool whole;
    public bool Whole { get { return IsVisible && whole; } }
    double widget, all;

    public Shelf()
    {
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = null;
        ShowInTaskbar = ShowActivated = IsHitTestVisible = false;
        Topmost = true;
        Left = Top = -10000;
        part.Children.Add(glass);
        Content = part;
        SourceInitialized += (s, e) => { hwnd = new WindowInteropHelper(this).Handle; SetWindowLong(hwnd, -20, GetWindowLong(hwnd, -20) | 0x080000A0); }; // no focus, not in Alt+Tab, clicks go through
    }

    // the colours of Mac Island & Dock, less see-through: there is text on it
    public static Brush Glass(bool light) { return new SolidColorBrush(light ? Color.FromArgb(0xC0, 255, 255, 255) : Color.FromArgb(0xB8, 30, 30, 36)); }
    public static Brush Edge(bool light) { return new SolidColorBrush(Color.FromArgb(light ? (byte)0xB3 : (byte)0x21, 255, 255, 255)); }

    public void Place(IntPtr bar, int left, int top, int right, int bottom, double scale, double own, bool first, bool light, int roomLeft, int roomTop, int roomRight)
    {
        if (!IsVisible) Show();
        if (Tag == null || (bool)Tag != light) { Tag = light; glass.Background = Glass(light); glass.BorderBrush = Edge(light); }
        part.Margin = new Thickness(roomLeft / scale, roomTop / scale + 3, roomRight / scale, 3);
        part.HorizontalAlignment = first ? HorizontalAlignment.Left : HorizontalAlignment.Right;
        widget = own;
        if (all != (right - left) / scale) { all = (right - left) / scale; part.BeginAnimation(WidthProperty, null); part.Width = all; whole = true; }
        Join(true);
        SetWindowPos(hwnd, bar, left - roomLeft, top - roomTop, right - left + roomLeft + roomRight, bottom - top + roomTop, 0x10);
    }

    public void Grow(double left, double up, double right) { glass.Margin = new Thickness(-left, -up, -right, 0); }

    // The dock is there, or it has gone and only the widget stays.
    public void Join(bool now)
    {
        if (now == whole) return;
        whole = now;
        part.BeginAnimation(WidthProperty, new DoubleAnimation(now ? all : widget, TimeSpan.FromMilliseconds(220)) { EasingFunction = new CubicEase() });
    }

    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int t, uint flags);
}

class Widget : Window
{
    static string T(string english) { return Text.T(english); }

    int offset = Settings.Get("Offset", -1); // from the left edge of the bar; -1: not moved yet, so next to the clock
    int dockOffset = Settings.Get("DockOffset", -1); // the same while the bar is a dock; -1: right beside it
    string place = Settings.Get("Place", ""); // "" automatic, "bar" or "free"
    string plateChoice = Settings.Get("Plate", ""); // "" automatic, "on" or "off"
    int freeX = Settings.Get("FreeX", int.MinValue), freeY = Settings.Get("FreeY", 0); // in pixels of the screen
    bool free, unreadable, dockHidden;
    RECT dock; // the part of the bar that is left when a mod cuts it down to a dock, from the corner of the bar
    bool Docked { get { return dock.Right > 0; } }
    readonly Stopwatch noBar = new Stopwatch(), noDock = new Stopwatch();
    double barWidth = SystemParameters.PrimaryScreenWidth;
    static bool light; // the taskbar is light
    int WidthPx { get { return !compact ? 258 : HasPlate ? 146 : 140; } }

    readonly TextBlock title = new TextBlock { Foreground = Brushes.White, FontSize = 12, FontWeight = FontWeights.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
    readonly TextBlock kind = new TextBlock { Foreground = Gray(0x98), FontSize = 11, TextTrimming = TextTrimming.CharacterEllipsis };
    readonly Border cover = new Border { Width = 38, Height = 38, CornerRadius = new CornerRadius(4), Background = Gray(0x30) };
    readonly Border plate = new Border { CornerRadius = new CornerRadius(22), BorderThickness = new Thickness(1) };
    readonly DockPanel root = new DockPanel();
    readonly Grid ground = new Grid { Background = Clickable };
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
        shelf = new Shelf();
        WindowStyle = WindowStyle.None;
        ResizeMode = ResizeMode.NoResize;
        AllowsTransparency = true;
        Background = null; // the room around the plate lets the mouse through
        ShowInTaskbar = false;
        ShowActivated = false;
        Topmost = true;
        FontFamily = new FontFamily("Segoe UI");
        Language = XmlLanguage.GetLanguage(Text.Language); // picks the right shapes of Chinese, Japanese and Korean characters
        UseLayoutRounding = true;
        Width = WidthPx;
        Height = 50;
        Left = Top = -10000; // off the screen until Sync() finds the bar

        text.Children.Add(title);
        text.Children.Add(kind);

        var info = new DockPanel { Background = Brushes.Transparent };
        DockPanel.SetDock(cover, Dock.Left);
        info.Children.Add(cover);
        info.Children.Add(text);
        open = MakeButton(info, T("Choose a wallpaper"), (s, e) => Engine.OpenPicker());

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
        Panel.SetZIndex(open, -1); // the buttons move over it when they grow
        plate.Child = root;
        ground.Children.Add(plate);
        Content = ground;
        shelf.IsVisibleChanged += (s, e) => watch.IsEnabled = shelf.IsVisible;
        watch.Tick += (s, e) => { if (OverDock()) StartMoving(); };

        hover.PlacementTarget = this; // above the room that the cover grows into
        hoverDelay.Tick += (s, e) => { hoverDelay.Stop(); if (preview && CursorInside() && (menu == null || !menu.IsOpen)) ShowPreview(); };
        MouseEnter += (s, e) => { if (preview) hoverDelay.Start(); };
        MouseLeave += (s, e) => HidePreview();
        MouseMove += (s, e) => StartMoving();
        ApplySettings();
        // a restart of the widget keeps what it knew about pause and sound
        var args = Environment.GetCommandLineArgs();
        muted = args.Contains("--muted");
        if (args.Contains("--paused")) ShowPaused(true);

        MouseRightButtonUp += (s, e) => { e.Handled = true; OpenMenu(); };
        PreviewMouseLeftButtonDown += (s, e) => { pressed = !MenuOpen; GetCursorPos(out grip); GetWindowRect(hwnd, out gripped); gripped.Left += side; };
        PreviewMouseMove += (s, e) =>
        {
            POINT p;
            if (e.LeftButton != MouseButtonState.Pressed || MenuOpen) pressed = false;
            if (!pressed || !GetCursorPos(out p)) return;
            if (!dragging && Math.Abs(p.X - grip.X) < 8 && (!free || Math.Abs(p.Y - grip.Y) < 8)) return;
            if (!dragging) { dragging = true; HidePreview(); CaptureMouse(); } // takes the mouse from the button, so letting go is not a click
            MoveTo(gripped.Left + p.X - grip.X, gripped.Top + p.Y - grip.Y);
        };
        LostMouseCapture += (s, e) => { if (dragging && !IsMouseCaptured) { dragging = pressed = false; SavePlace(); } };
        PreviewMouseLeftButtonUp += (s, e) => { if (dragging) { e.Handled = true; ReleaseMouseCapture(); } };

        var wheel = 0;
        MouseWheel += (s, e) =>
        {
            if (MenuOpen || dragging) return;
            wheel += e.Delta; // a touchpad sends small parts of a step
            var steps = wheel / 120;
            wheel %= 120;
            if (steps != 0) Move(-steps);
        };

        // Fast clicking only loads the wallpaper you stop on.
        apply.Tick += (s, e) =>
        {
            apply.Stop();
            if (pending.Id != loaded) Switch(pending); // back on the one that is loaded: nothing to do
        };

        SourceInitialized += (s, e) =>
        {
            hwnd = new WindowInteropHelper(this).Handle;
            SetWindowLong(hwnd, GWL_EXSTYLE, GetWindowLong(hwnd, GWL_EXSTYLE) | WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW);
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
            var tick = 0;
            timer.Tick += (s2, e2) => { Sync(); if (++tick % 3 == 0) CheckReadable(); Auto(); };
            timer.Start();
            // The timer alone would follow the bar up to half a second late.
            // Alt+Tab and the like cover the screen for a moment: only the timer hides the widget for a full-screen window, or it would blink.
            onEvent = (k, ev, h, obj, child, thread, time) => { if (ev == 3 || h == hooked && obj == 0) Dispatcher.BeginInvoke(new Action(() => { if (IsVisible && (ev != 3 || !FullScreenApp())) Sync(); })); };
            var front = SetWinEventHook(3, 3, IntPtr.Zero, onEvent, 0, 0, 0);
            Closed += (s2, e2) => { timer.Stop(); UnhookWinEvent(front); UnhookWinEvent(barHook); shelf.Close(); };
            HwndSource.FromHwnd(hwnd).AddHook(OnMessage);
            for (var i = 0; i < HotNames.Length; i++) if (Settings.Get("Hotkey" + i, false)) SetHotkey(i, true);
            SessionSwitchEventHandler session = (s2, e2) => { if (e2.Reason == SessionSwitchReason.SessionLock) locked = true; else if (e2.Reason == SessionSwitchReason.SessionUnlock) locked = false; };
            SystemEvents.SessionSwitch += session;
            Closed += (s2, e2) => SystemEvents.SessionSwitch -= session; // a static event would keep the widget alive
            var call = new EventWaitHandle(false, EventResetMode.AutoReset, CallName);
            var listen = ThreadPool.RegisterWaitForSingleObject(call, (state, late) => Dispatcher.BeginInvoke(new Action(OpenMenu)), null, -1, false);
            Closed += (s2, e2) => { listen.Unregister(null); call.Dispose(); };
            Sync();
        };
    }

    static readonly Brush Clickable = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0)); // alpha 0 would let clicks through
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

    string loaded; // the wallpaper last asked for here or last seen in the config
    readonly Stopwatch asked = new Stopwatch(); // runs until the config names it

    void Switch(Wallpaper w)
    {
        loaded = w.Id;
        asked.Restart();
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

    // ---- changing on its own
    static Func<DateTime> clock = () => DateTime.UtcNow;
    static Func<bool> engineRuns = () => new[] { "wallpaper64", "wallpaper32" }.Any(n => Process.GetProcessesByName(n).Length > 0);
    bool locked;
    int waited;
    int minutes = Settings.Get("Minutes", 0); // 0: never
    DateTime changedAt = clock();
    static readonly string[] Parts = { "Morning", "Day", "Evening", "Night" };
    static readonly int[] Starts = { 6, 12, 18, 23 };
    string partNow = Settings.Get("PartNow", ""); // the day and its part that were seen last, so a category chosen by hand stays until the next part

    static int PartAt(DateTime local) { return local.Hour < Starts[0] ? 3 : Array.FindLastIndex(Starts, h => h <= local.Hour); }

    void Auto()
    {
        // A pause is meant to last, and a game must not stutter while a wallpaper loads.
        if (paused || locked || MenuOpen || dragging || apply.IsEnabled || Cover.Active || FullScreenApp()) return;
        var local = clock().ToLocalTime();
        var part = local.AddHours(-Starts[0]).ToString("yyyyMMdd", CultureInfo.InvariantCulture) + PartAt(local); // the night belongs to the day before
        if (clock() < changedAt) changedAt = clock(); // the clock was set back
        if (part != partNow)
        {
            if (PartCategory(PartAt(local)) != "" && (waited++ % 10 != 0 || !engineRuns())) return; // a command would start it again; looks every 5 s
            waited = 0;
            Settings.Save("PartNow", partNow = part);
            UsePart(PartAt(local));
        }
        else if (minutes > 0 && (clock() - changedAt).TotalMinutes >= minutes)
        {
            changedAt = clock(); // also when there is nothing to change to
            if (engineRuns()) PickRandom();
        }
    }

    // "" means no change; a category, which may be "" for all, is saved with "=" before it
    static string PartCategory(int part) { return Settings.Get("Category" + Parts[part], ""); }

    void UsePart(int part)
    {
        var saved = PartCategory(part);
        if (saved == "" || saved == "=" + category) return;
        list = Engine.List();
        if (!list.Any(w => Categories.Match(w.Id, saved.Substring(1), rating))) return; // deleted or empty by now
        Settings.Save("Category", category = saved.Substring(1));
        ApplySettings();
        if (shownId == null || !Categories.Match(shownId, category, rating)) PickRandom();
    }

    static string CategoryLabel(string name) { return name == "" ? T("All") : name == Categories.None ? T("No category") : name; }

    void OpenAuto()
    {
        NewMenu();
        foreach (var n in new[] { 0, 5, 10, 30, 60 })
        {
            var every = n;
            Check(n == 0 ? T("Never") : string.Format(T("Every {0} min"), n), minutes == n, true, () => { Settings.Save("Minutes", minutes = every); changedAt = clock(); });
        }
        Line();
        Add(null, T("Category by time of day:"), false, () => { });
        for (var i = 0; i < Parts.Length; i++)
        {
            var part = i;
            var saved = PartCategory(i);
            Check(T(Parts[i]) + ", " + Starts[i] + ":00 – " + Starts[(i + 1) % Parts.Length] + ":00  ·  " + (saved == "" ? T("Do not change") : CategoryLabel(saved.Substring(1))), saved != "", true, () => OpenPart(part));
        }
        PopUp();
    }

    void OpenPart(int part)
    {
        list = Engine.List();
        NewMenu();
        var saved = PartCategory(part);
        Action<string, string> pick = (text, value) => Check(text, saved == value, true, () =>
        {
            Settings.Save("Category" + Parts[part], value);
            if (part == PartAt(clock().ToLocalTime())) UsePart(part);
        });
        pick(T("Do not change"), "");
        Line();
        foreach (var name in new[] { "" }.Concat(Categories.Names).Concat(new[] { Categories.None }))
            pick(CategoryLabel(name) + "  ·  " + list.Count(w => Categories.Match(w.Id, name, rating)), "=" + name);
        PopUp();
    }

    // ---- hotkeys: off until chosen, because they work in every program
    static readonly string[] HotNames = { "Next wallpaper", "Previous wallpaper", "Pause" }, HotKeys = { "PgDn", "PgUp", "Home" };
    static readonly uint[] HotCodes = { 0x22, 0x21, 0x24 };
    readonly bool[] hot = new bool[3];

    bool SetHotkey(int i, bool on)
    {
        UnregisterHotKey(hwnd, i + 1);
        hot[i] = on && RegisterHotKey(hwnd, i + 1, 0x4003, HotCodes[i]); // Ctrl+Alt, once while it is held down
        return hot[i] == on;
    }

    IntPtr OnMessage(IntPtr h, int message, IntPtr id, IntPtr keys, ref bool handled)
    {
        if (message != 0x312) return IntPtr.Zero;
        handled = true;
        if (MenuOpen || dragging) return IntPtr.Zero; // the menu is about the wallpaper it was opened on
        if ((int)id == 3) TogglePause(); else Move((int)id == 1 ? 1 : -1);
        return IntPtr.Zero;
    }

    void OpenHotkeys()
    {
        NewMenu();
        for (var i = 0; i < HotNames.Length; i++)
        {
            var key = i;
            var text = "Ctrl+Alt+" + HotKeys[i];
            Check(T(HotNames[i]) + "  ·  " + text, hot[i], true, () =>
            {
                var on = !hot[key];
                if (SetHotkey(key, on)) Settings.Save("Hotkey" + key, on);
                else MessageBox.Show(T("Another program uses these keys:") + " " + text, Title);
            });
        }
        PopUp();
    }

    // ---- updates: GitHub is asked only when the user clicks
    static string latest = "https://github.com/Sbirioni/wallpaper-engine-taskbar/releases/latest";

    void CheckUpdates()
    {
        ThreadPool.QueueUserWorkItem(x =>
        {
            Version found = null;
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = (System.Net.SecurityProtocolType)3072; // TLS 1.2; older ones are refused
                // The address it leads to ends with the version. A renamed repository first leads to its new name.
                var next = new Uri(latest);
                for (var i = 0; i < 3 && found == null && next.Scheme.StartsWith("http"); i++)
                {
                    var ask = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(next);
                    ask.Method = "HEAD";
                    ask.AllowAutoRedirect = false;
                    ask.Timeout = 10000;
                    using (var answer = ask.GetResponse())
                    {
                        var to = answer.Headers["Location"];
                        if (to == null || !Uri.TryCreate(next, to, out next)) break;
                        Version.TryParse(next.Segments.Last().TrimStart('v'), out found);
                    }
                }
            }
            catch (System.Net.WebException) { }
            Dispatcher.BeginInvoke(new Action(() => TellUpdate(found)));
        });
    }

    void TellUpdate(Version found)
    {
        var mine = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
        if (found == null) MessageBox.Show(this, T("GitHub cannot be reached. Try again later."), Title);
        else if (found <= new Version(mine)) MessageBox.Show(this, T("This is the latest version:") + " " + mine, Title);
        else if (MessageBox.Show(this, T("There is a new version. Open its page?") + "\n\n" + mine + " → " + found, Title, MessageBoxButton.YesNo) == MessageBoxResult.Yes) Engine.Start(new ProcessStartInfo(latest));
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
        item.IsCheckable = true; // tells a screen reader that the item can be ticked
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
        menu.PlacementTarget = plate;
        // A second start of the program opens the menu also while the widget is hidden.
        menu.Placement = IsWindowVisible(hwnd) ? PlacementMode.Top : PlacementMode.MousePoint;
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
        Add("\uE823", T("Change automatically…"), true, OpenAuto);
        Add("\uE8EC", T("Tag this wallpaper…"), current != null, () => OpenTags(current));
        Line();
        Add(paused ? "\uE768" : "\uE769", paused ? T("Resume") : T("Pause"), true, TogglePause);
        Add("\uE72C", T("Reload wallpaper"), current != null, () => Reload(current));
        Check(T("Mute"), muted, true, () => { muted = !muted; Engine.Control(muted ? "mute" : "unmute"); });
        Line();
        Add("\uE8A7", T("Workshop page"), current != null && !current.Own, () => Engine.Start(new ProcessStartInfo("steam://url/CommunityFilePage/" + current.Id)));
        Add("\uE838", T("Wallpaper folder"), current != null, () => Engine.Start(new ProcessStartInfo(Path.GetDirectoryName(current.Project))));
        Add("\uE713", T("Open Wallpaper Engine"), true, Engine.OpenApp);
        Line();
        Add("\uE8B2", T("Animation…"), true, OpenAnimations);
        Check(T("Compact mode"), compact, true, () => { compact = !compact; Settings.Save("Compact", compact); ApplySettings(); });
        Check(T("Preview on hover"), preview, true, () => { preview = !preview; Settings.Save("Preview", preview); ApplySettings(); });
        Check(T("Start with Windows"), AutoStart, true, () => AutoStart = !AutoStart);
        Add("\uE7C2", T("Place…"), true, OpenPlace);
        Add("\uE765", T("Hotkeys…"), true, OpenHotkeys);
        Add("\uE774", T("Language…"), true, OpenLanguages);
        Add("\uE896", T("Check for updates"), true, CheckUpdates);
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
        for (var h = FindWindowEx(IntPtr.Zero, IntPtr.Zero, "ViewBarSpotify", null); h != IntPtr.Zero; h = FindWindowEx(IntPtr.Zero, h, "ViewBarSpotify", null))
            if (IsWindowVisible(h) && GetWindowRect(h, out r) && r.Top >= b.Top && r.Left >= programs.Right && r.Left < right) right = r.Left; // the neighbour widget is busy space too
        return (int)((right - b.Left) / scale) - WidthPx - 4;
    }

    const string ThemeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

    void FollowTheme()
    {
        bool now;
        using (var k = Registry.CurrentUser.OpenSubKey(ThemeKey)) now = k != null && (k.GetValue("SystemUsesLightTheme") as int? ?? 0) != 0;
        var look = now + " " + HasPlate + " " + joined + " " + room;
        if (look == looked) return;
        looked = look;
        light = now;
        plate.Background = joined ? Clickable : !HasPlate ? null : Shelf.Glass(light);
        plate.BorderBrush = joined || !HasPlate ? null : Shelf.Edge(light);
        cover.CornerRadius = new CornerRadius(HasPlate ? 9 : 4);
        title.Foreground = Ink;
        kind.Foreground = HasPlate ? Dim : Gray(light ? (byte)0x58 : (byte)0x98);
        foreach (var b in root.Children.OfType<Button>()) b.Foreground = (Brush)b.Tag ?? Dim;
    }

    void Shift(int by)
    {
        RECT r;
        if (free) { if (GetWindowRect(hwnd, out r)) MoveTo(r.Left + by, r.Top); }
        else if (!Docked) offset = Fit(shownAt + by);
        else if (Fit(shownAt + by) == shownAt) return; // at the end of the bar
        else if (BesideDock(Fit(shownAt + by)) != shownAt) dockOffset = BesideDock(Fit(shownAt + by));
        else dockOffset = by > 0 ? (int)Math.Ceiling(dock.Right / scale) + Gap : (int)(dock.Left / scale) - Gap - WidthPx; // over to its other side
        SavePlace();
        Sync();
    }

    const int Gap = 4;
    double scale = 1;
    POINT grip;
    RECT gripped, barAt;
    bool dragging, pressed; // pressed: on the widget, not in its menu
    bool MenuOpen { get { return menu != null && menu.IsOpen; } }

    void MoveTo(int x, int y)
    {
        var at = Fit((int)Math.Round((x - barAt.Left) / scale));
        if (free) { freeX = x; freeY = y; }
        else if (Docked) dockOffset = at;
        else offset = at;
        Sync();
    }

    // Keeps a place next to the dock; one on it goes to the nearest side with room.
    int BesideDock(int x)
    {
        int from = (int)(dock.Left / scale), to = (int)Math.Ceiling(dock.Right / scale);
        if (x >= 0 && (x + WidthPx <= from || x >= to && x + WidthPx <= barWidth)) return Fit(x);
        var left = x < 0 || x + WidthPx / 2 < (from + to) / 2;
        if (left ? from - Gap < WidthPx : to + Gap + WidthPx > barWidth) left = !left;
        return Fit(left ? from - Gap - WidthPx : to + Gap);
    }

    // Mods that turn the bar into a dock cut its window down to the icons and leave the rest transparent.
    void FindDock(IntPtr bar, RECT b)
    {
        RECT cut;
        var width = b.Right - b.Left;
        if (GetWindowRgnBox(bar, out cut) > 1 && cut.Right > cut.Left && cut.Right - cut.Left < width * 9 / 10)
        {
            noDock.Reset();
            dockHidden = cut.Bottom - cut.Top < 12 * scale && (b.Top < screen.Top || b.Bottom > screen.Bottom);
            dock.Left = cut.Left;
            dock.Right = cut.Right;
            // its height can only be seen while the bar is not sliding
            if (b.Top >= screen.Top && b.Bottom <= screen.Bottom && cut.Bottom - cut.Top >= 24) { dock.Top = cut.Top; dock.Bottom = cut.Bottom; }
            else if (dock.Bottom == 0) dock.Bottom = b.Bottom - b.Top;
            return;
        }
        dockHidden = false;
        // The cut is gone for a moment while the dock slides and as long as the mouse is on it.
        POINT p;
        if (!GetCursorPos(out p) || p.X >= b.Left && p.X < b.Right && p.Y >= b.Top && p.Y < b.Bottom) { noDock.Reset(); return; }
        noDock.Start();
        if (noDock.ElapsedMilliseconds > 5000) dock = new RECT();
    }

    bool HasPlate { get { return plateChoice == "" ? free || Docked || unreadable : plateChoice == "on"; } }

    // A mod can make the bar transparent, and then white text may stand on a white window.
    void CheckReadable()
    {
        RECT r;
        if (free || Docked || plateChoice != "" || !IsWindowVisible(hwnd) || !GetWindowRect(hwnd, out r)) return;
        try
        {
            double sum = 0;
            var n = 0;
            using (var strip = new System.Drawing.Bitmap(2, r.Bottom - r.Top))
            using (var g = System.Drawing.Graphics.FromImage(strip))
                foreach (var x in new[] { r.Left - 4, r.Right + 2 }) // right beside the widget, where only the bar is
                {
                    if (x < barAt.Left || x + 2 > barAt.Right) continue;
                    g.CopyFromScreen(x, r.Top, 0, 0, strip.Size);
                    for (var y = 0; y < strip.Height; y++) { var c = strip.GetPixel(0, y); sum += .2126 * Math.Pow(c.R / 255.0, 2.2) + .7152 * Math.Pow(c.G / 255.0, 2.2) + .0722 * Math.Pow(c.B / 255.0, 2.2); n++; }
                }
            if (n == 0) return;
            var bad = light ? sum / n < .1 : sum / n > .35; // contrast under 3
            if (bad == unreadable) { doubts = 0; return; }
            if (++doubts < (bad ? 2 : 6)) return; // not for something that only passes by
            unreadable = bad;
            doubts = 0;
        }
        catch (Exception) { } // the screen is locked
    }
    int doubts;

    void Restart() { Process.Start(Self, "--restart" + (paused ? " --paused" : "") + (muted ? " --muted" : "")); Close(); }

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

    void OpenPlace()
    {
        NewMenu();
        Check(T("Automatic"), place == "", true, () => { offset = dockOffset = -1; plateChoice = ""; SetPlace(""); });
        Check(T("On the taskbar"), place == "bar", !noBar.IsRunning, // without one the widget would be gone, and this menu with it
            () => SetPlace("bar"));
        Check(T("Anywhere: drag it"), place == "free", true, () =>
        {
            RECT r;
            if (GetWindowRect(hwnd, out r)) { freeX = r.Left + side; freeY = r.Top + room; } // from where it stands now
            SetPlace("free");
        });
        Line();
        Check(T("Background"), HasPlate, true, () => { plateChoice = HasPlate ? "off" : "on"; SetPlace(place); });
        Line();
        Add("\uE76B", T("Move left"), true, () => Shift(-20)).StaysOpenOnClick = true;
        Add("\uE76C", T("Move right"), true, () => Shift(20)).StaysOpenOnClick = true;
        PopUp();
    }

    void SetPlace(string now)
    {
        place = now;
        SavePlace();
        Sync();
    }

    void SavePlace()
    {
        Settings.Save("Place", place);
        Settings.Save("Plate", plateChoice);
        Settings.Save("Offset", offset);
        Settings.Save("DockOffset", dockOffset);
        if (freeX != int.MinValue) { Settings.Save("FreeX", freeX); Settings.Save("FreeY", freeY); }
    }

    void OpenLanguages()
    {
        NewMenu();
        var saved = Settings.Get("Language", "");
        Func<string, string, MenuItem> pick = (text, language) => Check(text, saved == language, true, () => { Settings.Save("Language", language); Restart(); });
        pick(T("Same as Windows"), "");
        Line();
        foreach (var language in Text.Languages)
        {
            var name = new CultureInfo(language).NativeName; // Windows writes some of them with a small letter
            pick(char.ToUpperInvariant(name[0]) + name.Substring(1), language).Icon = Flags.Get(language);
        }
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
            Check(text + "  ·  " + count, category == name, count > 0 || name == "", () => Choose(name, rating));
        };
        pick(T("All"), "");
        foreach (var name in Categories.Names) pick(name, name);
        pick(T("No category"), Categories.None);
        Line();
        Action<string, string> rate = (text, value) =>
        {
            var count = list.Count(w => Categories.Match(w.Id, category, value));
            Check(text + "  ·  " + count, rating == value, count > 0 || value == "", () => Choose(category, value));
        };
        rate(T("Any"), "");
        foreach (var level in Categories.Ratings) rate(Categories.Label(level), level);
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
            System.Windows.Forms.Application.EnableVisualStyles(); // without it the window looks like Windows 95
            Categories.Add(Microsoft.VisualBasic.Interaction.InputBox(T("Category name"), Title).Trim());
            OpenTags(w);
        });
        Line();
        foreach (var name in Categories.Ratings)
        {
            var level = name;
            Check(Categories.Label(name), Categories.RatingOf(w.Id) == name, true, () => Categories.Rate(level, w.Id));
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
            <Border x:Name='row' Background='Transparent' CornerRadius='4' Height='28' Margin='4,0'>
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
    <Style TargetType='ScrollBar'>
      <Setter Property='Width' Value='6'/>
      <Setter Property='MinWidth' Value='6'/>
      <Setter Property='Margin' Value='0,4,3,4'/>
      <Setter Property='Template'>
        <Setter.Value>
          <ControlTemplate TargetType='ScrollBar'>
            <Track x:Name='PART_Track' IsDirectionReversed='True'>
              <Track.Thumb>
                <Thumb>
                  <Thumb.Template><ControlTemplate TargetType='Thumb'><Border Background='#5A5A5E' CornerRadius='3'/></ControlTemplate></Thumb.Template>
                </Thumb>
              </Track.Thumb>
            </Track>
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
        if (shownId != null && shownId != w.Id) { jumping.Restart(); StartMoving(); }
        shownId = w.Id;
        title.Text = w.Title;
        kind.Text = w.Type;
        cover.Background = LoadPreview(w.Preview, 110);
        if (hover.IsOpen) ShowPreview();
    }

    void ShowPreview()
    {
        var w = list.Find(x => x.Id == shownId);
        var image = w == null ? null : LoadPreview(w.Preview, 480) as ImageBrush;
        if (image == null) { hover.IsOpen = false; return; }
        var source = (BitmapSource)image.ImageSource;
        var box = new StackPanel();
        box.Children.Add(new Border { Width = 240, Height = Math.Min(240, 240.0 * source.PixelHeight / source.PixelWidth), CornerRadius = new CornerRadius(6), Background = image });
        box.Children.Add(new TextBlock { Text = w.Title, Foreground = Brushes.White, FontSize = 12, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap, MaxWidth = 232, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(4, 7, 4, 0) });
        box.Children.Add(new TextBlock { Text = w.Type, Foreground = Gray(0x98), FontSize = 11, Margin = new Thickness(4, 0, 4, 2) });
        hover.Child = new Border { Background = Gray(0x1A), BorderBrush = Gray(0x3A), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8), Padding = new Thickness(6), Margin = new Thickness(0, 0, 0, 4), Child = box };
        TextElement.SetFontFamily(hover.Child, FontFamily);
        hover.HorizontalOffset = side / scale;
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
        filter.ToolTip = T("Category") + ": " + CategoryLabel(category) + (rating == "" ? "" : ", " + Categories.Label(rating));
        open.ToolTip = preview ? null : T("Choose a wallpaper"); // the tooltip would cover the preview
        if (hwnd != IntPtr.Zero) Sync();
    }

    // height 0 keeps the original size
    static Brush LoadPreview(string path, int height)
    {
        try
        {
            var data = new MemoryStream(File.ReadAllBytes(path));
            // GDI+ only tells the format here: decoding every picture through it costs 100 ms a click.
            using (var file = System.Drawing.Image.FromStream(data, false, false))
                if (file.RawFormat.Equals(ImageFormat.Gif))
                {
                    // Animated previews often start with a black frame, so take the middle one.
                    file.SelectActiveFrame(FrameDimension.Time, file.GetFrameCount(FrameDimension.Time) / 2);
                    data = new MemoryStream();
                    file.Save(data, ImageFormat.Png);
                }
            data.Position = 0;
            var img = new BitmapImage();
            img.BeginInit();
            img.CacheOption = BitmapCacheOption.OnLoad;
            img.DecodePixelHeight = height;
            img.StreamSource = data;
            img.EndInit();
            return new ImageBrush(img) { Stretch = Stretch.UniformToFill };
        }
        catch (Exception) { return Gray(0x30); }
    }

    void TogglePause()
    {
        Engine.Control(paused ? "play" : "pause");
        ShowPaused(!paused);
    }

    void ShowPaused(bool now)
    {
        paused = now;
        changedAt = clock();
        ((TextBlock)pause.Content).Text = paused ? "\uE768" : "\uE769";
        pause.ToolTip = paused ? T("Resume") : T("Pause");
        AutomationProperties.SetName(pause, (string)pause.ToolTip);
    }

    void Sync()
    {
        // React only to a change, so a click is not undone before the config is rewritten.
        // While a switch is under way the config may still name the wallpaper before it.
        var id = apply.IsEnabled || Cover.Active ? null : Engine.CurrentId();
        // Wallpaper Engine is still loading what was asked for: the config names the wallpaper before it.
        if (asked.IsRunning && id != null)
        {
            if (id == loaded) asked.Reset();
            else if (asked.ElapsedMilliseconds > 5000) { asked.Reset(); seenId = null; } // it did not load: show what is really there
            else id = null;
        }
        if (id != null && id != seenId)
        {
            seenId = loaded = id;
            changedAt = clock();
            var i = list.FindIndex(w => w.Id == id);
            if (i < 0) { list = Engine.List(); i = list.FindIndex(w => w.Id == id); }
            if (i >= 0) Show(i);
            else { shownId = id; title.Text = id; kind.Text = "wallpaper engine"; cover.Background = Gray(0x30); }
        }

        if (hover.IsOpen && !CursorInside()) HidePreview(); // a fast move can skip MouseLeave

        var bar = FindWindow("topbar", null);
        var windows = bar == IntPtr.Zero;
        if (windows) bar = FindWindow("Shell_TrayWnd", null);
        if (bar != hooked) { uint pid; UnhookWinEvent(barHook); hooked = bar; barHook = bar == IntPtr.Zero ? IntPtr.Zero : SetWinEventHook(0x8001, 0x800B, IntPtr.Zero, onEvent, 0, GetWindowThreadProcessId(bar, out pid), 0); }
        var r = new RECT();
        var usable = bar != IntPtr.Zero && IsWindowVisible(bar) && GetWindowRect(bar, out r) && r.Right - r.Left > r.Bottom - r.Top;
        if (usable) noBar.Reset(); else noBar.Start();
        // Another dock that hides the taskbar for good would take the widget and its menu with it.
        free = place == "free" || place == "" && noBar.ElapsedMilliseconds > 5000;
        if (free) Own(hwnd, IntPtr.Zero); else if (windows && bar != IntPtr.Zero) AttachTo(bar);
        if (!free && !usable || FullScreenApp()) { HidePreview(); ShowWindow(hwnd, SW_HIDE); shelf.Hide(); return; }
        scale = PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice.M11;
        RECT now;
        if (!free) screen = ScreenOf(r);
        // The bar hides itself, but the widget waits while it is in use: some docks go as soon as the mouse is on it.
        if (!free && (r.Top < screen.Top || r.Bottom > screen.Bottom + 2) && (MenuOpen || dragging || CursorInside()) && IsWindowVisible(hwnd) && GetWindowRect(hwnd, out now) && now.Top + room >= screen.Top && now.Bottom <= screen.Bottom + 2)
        {
            shelf.Join(false);
            return;
        }
        if (!free) { barAt = r; FindDock(bar, r); }
        if (free) r = Floating();
        else if (Docked) { r.Bottom = r.Top + dock.Bottom; r.Top += dock.Top; }
        // what is left of a hidden bar
        if (!free && (dockHidden || Math.Min(r.Bottom, screen.Bottom) - Math.Max(r.Top, screen.Top) < 12 * scale)) { HidePreview(); ShowWindow(hwnd, SW_HIDE); shelf.Hide(); return; }
        room = Docked && !free ? (int)(24 * scale) : 0; // for the icons to grow into, as in the dock
        // 48 on Windows 11, 40 on Windows 10, 30 there with small buttons
        var gap = room > 0 ? 3 : 0; // docks leave one to the edge of the screen
        var height = (r.Bottom - r.Top) / scale - gap * 2;
        cover.Width = cover.Height = Math.Max(16, Math.Min(HasPlate ? 34 : 38, height - 6));
        kind.Visibility = height < 36 ? Visibility.Collapsed : Visibility.Visible;
        var bare = r;
        if (!free)
        {
            barWidth = (r.Right - r.Left) / scale;
            shownAt = Docked ? BesideDock(dockOffset) : Fit(offset < 0 ? BesideClock(bar, r, scale) : offset);
            r.Left += (int)(shownAt * scale);
        }
        int wide = (int)(WidthPx * scale), near = (int)((Gap + 2) * scale) + 2; // three roundings
        bare.Right = bare.Left + dock.Right;
        bare.Left += dock.Left;
        var before = r.Left + wide <= bare.Left;
        first = before;
        side = room > 0 ? (int)(30 * scale) : 0;
        joined = room > 0 && plateChoice != "off" && DockBare && (before ? bare.Left - r.Left - wide <= near : r.Left >= bare.Right && r.Left - bare.Right <= near);
        FollowTheme();
        if (joined)
        {
            // the limits are the mod's own; its icons are smaller than set when the bar is too low for them
            double set = DockSetting("dock.iconSize", 46, 24, 64);
            dockIcon = Math.Min(set, Math.Max(12, ((dock.Bottom - dock.Top) / scale - 11) / 1.456));
            dockGap = DockSetting("dock.iconGap", 8, 0, 32) * dockIcon / set;
            dockMost = DockSetting("icons.magnification", 100, 100, 200) / 100.0;
            dockRange = DockSetting("icons.magnificationRange", 150, 40, 300);
            int past = (int)(DockMargin * scale), far = (int)(60 * scale); // the cut is wider than the icons' own place
            shelf.Place(bar, before ? r.Left : bare.Left + past, r.Top, before ? bare.Right - past : r.Left + wide, r.Bottom, scale, wide / scale, before, light, before ? side : far, Math.Max(room, dock.Top), before ? far : side);
        }
        else shelf.Hide();
        Arrange();
        uint flags = SWP_NOACTIVATE | SWP_SHOWWINDOW;
        if (!(free ? Covered() : IsAbove(bar))) flags |= SWP_NOZORDER;
        SetWindowPos(hwnd, HWND_TOPMOST, r.Left - side, r.Top - room, wide + side * 2, r.Bottom - r.Top + room, flags);
    }

    readonly Shelf shelf; // made after the widget, which has to be the main window
    int room, side; // above and on both sides of the plate, for it to grow into, in pixels
    bool first; // left of the dock
    double up, left, right, dockUp, dockWider; // how much the plate and the dock have grown
    const double DockMargin = 34; // the mod cuts the bar this much wider than the dock
    double dockIcon, dockGap, dockMost, dockRange;
    readonly DispatcherTimer watch = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
    bool joined;
    string looked;

    // The dock of Mac Island & Dock with its own background turned off: the widget and the dock share one.
    const string DockKey = @"HKEY_LOCAL_MACHINE\SOFTWARE\Windhawk\Engine\Mods\mac-island-dock\Settings";
    static int DockSetting(string name, int missing, int least, int most) { return Math.Max(least, Math.Min(most, Registry.GetValue(DockKey, name, missing) as int? ?? missing)); }
    static bool DockBare { get { return DockSetting("dock.background", 1, 0, 1) == 0; } }

    // ---- the icons grow under the mouse and the cover jumps with a new wallpaper, by the numbers of that dock
    class Lens { public FrameworkElement Icon; public double Most, Range, Now = 1; public ScaleTransform Size = new ScaleTransform(); public TranslateTransform Aside = new TranslateTransform(); }
    List<Lens> lenses; // from left to right, the cover first
    readonly TranslateTransform jump = new TranslateTransform(), aside = new TranslateTransform();
    readonly Stopwatch jumping = new Stopwatch(), frame = new Stopwatch();
    bool moving;

    void StartMoving()
    {
        if (room == 0 || moving || !SystemParameters.ClientAreaAnimation) return;
        if (lenses == null)
        {
            lenses = new List<Lens> { new Lens { Icon = cover, Most = 1.4, Range = 150 } };
            cover.RenderTransformOrigin = new Point(.5, 1);
            cover.RenderTransform = new TransformGroup { Children = { lenses[0].Size, lenses[0].Aside, jump } };
            text.RenderTransform = aside;
            foreach (var b in root.Children.OfType<Button>().Where(b => b != open).Reverse())
            {
                var l = new Lens { Icon = (FrameworkElement)b.Content, Most = 1.7, Range = 50 };
                l.Icon.RenderTransformOrigin = new Point(.5, .7);
                l.Icon.RenderTransform = l.Size;
                b.RenderTransform = l.Aside;
                lenses.Add(l);
            }
        }
        moving = true;
        frame.Restart();
        CompositionTarget.Rendering += Step;
    }

    static double Bell(double distance) { return distance < 1 ? .5 + .5 * Math.Cos(Math.PI * distance) : 0; }

    void Step(object sender, EventArgs e)
    {
        var dt = Math.Min(.05, frame.Elapsed.TotalSeconds);
        if (dt == 0) return;
        frame.Restart();
        var follow = 1 - Math.Exp(-dt * 18);
        var over = room > 0 && !dragging && IsWindowVisible(hwnd) && CursorInside();
        var mouse = over ? Mouse.GetPosition(root).X : 0;
        var busy = over;
        foreach (var l in lenses)
        {
            // from where the icon rests, not from where it was pushed to
            var rest = l.Icon.TranslatePoint(new Point(l.Icon.ActualWidth / 2, 0), root).X - l.Aside.X;
            var to = over ? 1 + (l.Most - 1) * Bell(Math.Abs(mouse - rest) / l.Range) : 1;
            l.Now += (to - l.Now) * follow;
            if (Math.Abs(to - l.Now) < .002) l.Now = to; else busy = true;
        }
        double high = 0, wide = 0;
        if (OverDock()) { busy = true; DockGrowth(out high, out wide); }
        dockUp += (high - dockUp) * follow;
        dockWider += (wide - dockWider) * follow;
        if (Math.Abs(high - dockUp) + Math.Abs(wide - dockWider) < .1) { dockUp = high; dockWider = wide; } else busy = true;
        Swell();
        // three jumps of 0.42 s, each a little lower
        var t = jumping.Elapsed.TotalSeconds / .42;
        if (!jumping.IsRunning || t >= 3) { jumping.Reset(); jump.Y = 0; }
        else { busy = true; var part = t - Math.Floor(t); var space = room / scale + 3 + (root.ActualHeight - 2 - cover.Height) / 2 - cover.Height * (lenses[0].Now - 1); jump.Y = -Math.Max(0, Math.Min(.55 * cover.Height, space)) * (1 - .18 * Math.Floor(t)) * 4 * part * (1 - part); }
        if (busy) return;
        moving = false;
        CompositionTarget.Rendering -= Step;
    }

    // The icons make room for each other, and the plate grows with them: up, and away from the dock.
    void Swell()
    {
        var all = lenses.Sum(l => l.Icon.ActualWidth * (l.Now - 1));
        // away from the dock, as far as the bar goes
        var away = Math.Min(all, Math.Max(0, first ? shownAt : barWidth - shownAt - WidthPx));
        left = first ? away : all - away;
        right = all - left;
        var at = -left;
        foreach (var l in lenses)
        {
            var more = l.Icon.ActualWidth * (l.Now - 1);
            l.Size.ScaleX = l.Size.ScaleY = l.Now;
            l.Aside.X = at + more / 2;
            at += more;
            if (l == lenses[0]) aside.X = at;
        }
        // whole pixels, or the text would tremble
        up = Math.Round(Math.Min(room / scale, lenses.Max(l => l.Icon.ActualHeight * (l.Now - 1))) * scale) / scale;
        left = Math.Round(Math.Min(side, left * scale)) / scale;
        right = Math.Round(Math.Min(side, right * scale)) / scale;
        Arrange();
    }

    void Arrange()
    {
        double gap = room > 0 ? 3 : 0; // docks leave a gap to the edge of the screen
        ground.Margin = new Thickness(side / scale, room / scale, side / scale, 0);
        plate.Margin = new Thickness(-left, gap - up, -right, gap);
        root.Margin = HasPlate ? new Thickness(12 + left, -1 + up, 8 + right, -1) : new Thickness(7 + left, -1 + up, 5 + right, -1); // clear of the round ends
        if (joined) shelf.Grow(first ? left : dockWider, Math.Max(up, dockUp), first ? dockWider : right);
    }

    // ---- the same for the dock's own icons, which stand on the shared background
    bool OverDock()
    {
        POINT p;
        return joined && !dragging && shelf.Whole && IsWindowVisible(hwnd) && GetCursorPos(out p) && p.X >= barAt.Left + dock.Left + DockMargin * scale && p.X < barAt.Left + dock.Right - DockMargin * scale && p.Y >= barAt.Top + dock.Top - dockUp * scale && p.Y < barAt.Bottom;
    }

    void DockGrowth(out double high, out double wide)
    {
        POINT p;
        GetCursorPos(out p);
        DockGrowth((p.X - barAt.Left - dock.Left) / scale - DockMargin, out high, out wide);
    }

    // x: from the left end of the dock. wide: what it grows by on each side.
    void DockGrowth(double x, out double high, out double wide)
    {
        double width = (dock.Right - dock.Left) / scale - DockMargin * 2, step = dockIcon + dockGap, most = 0, sum = 0;
        var count = Math.Max(1, (int)((width - dockGap) / step));
        for (var i = 0; i < count; i++)
        {
            var bell = Bell(Math.Abs(x - (width / 2 + (i - (count - 1) / 2.0) * step)) / dockRange);
            most = Math.Max(most, bell);
            sum += bell;
        }
        high = Math.Min(dock.Top / scale, dockIcon * (dockMost - 1) * most);
        wide = Math.Min(60, dockIcon * (dockMost - 1) * sum / 2);
    }

    // A hidden bar lies mostly on the screen below it, so its own one is the last that held it whole.
    System.Drawing.Rectangle ScreenOf(RECT b)
    {
        var all = screens();
        var at = Array.FindIndex(all, s => s.Contains(System.Drawing.Rectangle.FromLTRB(b.Left, b.Top, b.Right, b.Bottom)));
        if (at >= 0) barOn = at;
        return barOn >= 0 && barOn < all.Length ? all[barOn] : System.Windows.Forms.Screen.PrimaryScreen.Bounds;
    }
    static Func<System.Drawing.Rectangle[]> screens = () => System.Windows.Forms.Screen.AllScreens.Select(s => s.Bounds).ToArray();
    int barOn = -1;
    System.Drawing.Rectangle screen;

    // On its own, without the taskbar; always whole on one of the screens.
    RECT Floating()
    {
        int w = (int)(WidthPx * scale), h = (int)(50 * scale), edge = (int)(8 * scale);
        if (freeX == int.MinValue) { var a = System.Windows.Forms.Screen.PrimaryScreen.WorkingArea; freeX = a.Left + edge; freeY = a.Bottom - edge - h; }
        var s = System.Windows.Forms.Screen.FromRectangle(new System.Drawing.Rectangle(freeX, freeY, w, h)).Bounds;
        int x = Math.Max(s.Left, Math.Min(s.Right - w, freeX)), y = Math.Max(s.Top, Math.Min(s.Bottom - h, freeY));
        return new RECT { Left = x, Top = y, Right = x + w, Bottom = y + h };
    }

    // A dock of another program rises over the widget when it is clicked. The program in use, its menus and notifications may cover it.
    bool Covered()
    {
        RECT r, o;
        int cloaked; // Windows keeps some full-screen windows that are never drawn
        uint used, its;
        GetWindowThreadProcessId(GetForegroundWindow(), out used);
        var cls = new StringBuilder(64);
        GetWindowRect(hwnd, out r);
        for (var h = GetWindow(hwnd, GW_HWNDPREV); h != IntPtr.Zero; h = GetWindow(h, GW_HWNDPREV))
        {
            if (!IsWindowVisible(h)) continue;
            if (GetClassName(h, cls, 64) > 0 && Taskbars.Contains(cls.ToString()) && GetWindowRect(h, out o) && o.Left < r.Right && o.Right > r.Left && o.Top < r.Bottom && o.Bottom > r.Top) return true; // lower than the widget, so never over all of it
            if (GetWindowThreadProcessId(h, out its) != 0 && its != used && GetClassName(h, cls, 64) > 0 && !ShellWindows.Contains(cls.ToString()) && DwmGetWindowAttribute(h, 14, out cloaked, 4) == 0 && cloaked == 0 && GetWindowRect(h, out o) && o.Left <= r.Left && o.Right >= r.Right && o.Top <= r.Top && o.Bottom >= r.Bottom) return true;
        }
        return false;
    }

    static readonly string[] Taskbars = { "Shell_TrayWnd", "Shell_SecondaryTrayWnd" };

    bool CursorInside()
    {
        POINT p;
        RECT r;
        return GetCursorPos(out p) && GetWindowRect(hwnd, out r) && p.X >= r.Left + side - left * scale && p.X < r.Right - side + right * scale && p.Y >= r.Top + room - up * scale && p.Y < r.Bottom;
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
        // A maximized window hangs its frame over the edges, so it reaches all of them when the bar hides itself.
        if (r.Left < 0 && r.Top < 0 && (GetWindowLong(h, -16) & 0x01040000) == 0x01040000) return false;
        return r.Left <= 0 && r.Top <= 0 && r.Right >= GetSystemMetrics(0) && r.Bottom >= GetSystemMetrics(1);
    }

    [STAThread]
    static int Main(string[] args)
    {
        if (args.Contains("--check")) try { return Check(); } catch (Exception) { return 6; }
        using (var one = new Mutex(false, @"Local\wallpaper-engine-taskbar"))
        {
            try { if (!one.WaitOne(args.Contains("--restart") ? 5000 : 0)) return Call(); }
            catch (AbandonedMutexException) { } // the previous widget was killed; the lock is ours
            try { new Application { ShutdownMode = ShutdownMode.OnMainWindowClose }.Run(new Widget()); return 0; }
            catch (Exception e) { MessageBox.Show(e.GetBaseException().Message, "Wallpaper Engine Taskbar"); return 1; }
        }
    }

    const string CallName = @"Local\wallpaper-engine-taskbar-menu";

    // Started a second time: the widget that is running shows its menu, in case it cannot be found on the screen.
    static int Call()
    {
        EventWaitHandle call;
        if (!EventWaitHandle.TryOpenExisting(CallName, out call)) return 0;
        AllowSetForegroundWindow(-1); // or a click elsewhere would not close the menu
        using (call) call.Set();
        return 0;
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
    [DllImport("user32.dll")] static extern bool AllowSetForegroundWindow(int process);
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint with, uint key);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
    delegate void WinEvent(IntPtr hook, uint ev, IntPtr h, int obj, int child, uint thread, uint time);
    WinEvent onEvent; // kept here, or it is collected while Windows still calls it
    IntPtr barHook, hooked;
    [DllImport("user32.dll")] static extern IntPtr SetWinEventHook(uint first, uint last, IntPtr module, WinEvent call, uint process, uint thread, uint flags);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int what, out int value, int size);
    [DllImport("user32.dll")] static extern int GetWindowRgnBox(IntPtr h, out RECT r);
    [DllImport("user32.dll")] static extern bool UnhookWinEvent(IntPtr hook);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint process);
}
