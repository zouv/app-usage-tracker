namespace AppUsageTracker.Models;

public sealed class AppSettings
{
    public bool AutoStart { get; set; } = true;

    public bool StartMinimized { get; set; }

    public bool MinimizeToTrayOnClose { get; set; } = true;

    /// <summary>呼出/隐藏主窗口的全局快捷键，形如 Ctrl+Alt+T。</summary>
    public string Hotkey { get; set; } = "Ctrl+Alt+T";

    public bool ExcludeIdleTime { get; set; } = true;

    public int IdleThresholdMinutes { get; set; } = 5;

    public int ShortSwitchSeconds { get; set; } = 5;

    public int HeartbeatSeconds { get; set; } = 15;

    public int AutoSaveSeconds { get; set; } = 60;

    public int MaxHistoryDays { get; set; } = 365;

    public string Theme { get; set; } = "System";

    /// <summary>界面语言，取值 zh-CN（中文）或 en-US（English），默认中文。</summary>
    public string Language { get; set; } = "zh-CN";

    public bool NotificationsEnabled { get; set; } = true;

    /// <summary>每日摘要通知的触发小时（0-23）。</summary>
    public int DailySummaryHour { get; set; } = 18;

    /// <summary>每日摘要通知的触发分钟（0-59）。</summary>
    public int DailySummaryMinute { get; set; }

    /// <summary>倒计时时长（秒），由时/分/秒输入合成，至少 1 秒。</summary>
    public int TimerDurationSeconds { get; set; } = 1500;

    /// <summary>旧版「总分钟」字段：仅用于旧配置一次性迁移到 <see cref="TimerDurationSeconds"/>，迁移后清零。</summary>
    public int TimerDurationMinutes { get; set; }

    /// <summary>倒计时运行期间是否在桌面置顶显示可拖拽面板。</summary>
    public bool TimerShowPanel { get; set; } = true;

    /// <summary>倒计时面板宽度（像素），60–480；数字过宽时会自动缩小字号。</summary>
    public int TimerPanelWidth { get; set; } = 220;

    /// <summary>倒计时面板高度（像素），40–400。</summary>
    public int TimerPanelHeight { get; set; } = 80;

    /// <summary>倒计时面板数字字号（像素），12–96；面板过窄时自动缩小，状态文字按比例缩放。</summary>
    public int TimerPanelFontSize { get; set; } = 32;

    /// <summary>面板文字不透明度（百分比），20–100。</summary>
    public int TimerPanelTextOpacity { get; set; } = 100;

    /// <summary>面板底板不透明度（百分比），0–100；0 为只剩悬浮文字。</summary>
    public int TimerPanelBaseOpacity { get; set; } = 90;

    /// <summary>旧版整窗不透明度字段：仅用于一次性迁移到文字/底板不透明度，迁移后清零。</summary>
    public int TimerPanelOpacity { get; set; }

    /// <summary>全屏桌布底板不透明度（百分比），10–100；桌布文字保持不透明。</summary>
    public int TimerOverlayOpacity { get; set; } = 50;

    /// <summary>全屏桌布显示屏幕的设备名（如 \\.\DISPLAY1）；"*" 表示全部屏幕，空或设备不存在时回退主屏。</summary>
    public string TimerOverlayScreen { get; set; } = string.Empty;

    /// <summary>全屏桌布文字字号（像素），12–96；关闭提示按比例同步缩放。</summary>
    public int TimerOverlayFontSize { get; set; } = 22;

    /// <summary>倒计时结束后自动执行的动作。</summary>
    public TimerEndAction TimerEndAction { get; set; } = TimerEndAction.LockScreen;

    /// <summary>面板拖拽后的位置（屏幕坐标）；null 表示使用默认位置。</summary>
    public double? TimerPanelLeft { get; set; }

    /// <summary>面板拖拽后的位置（屏幕坐标）；null 表示使用默认位置。</summary>
    public double? TimerPanelTop { get; set; }
}

/// <summary>倒计时结束动作：系统锁屏，或全屏半透明桌布（Esc 关闭）。</summary>
public enum TimerEndAction
{
    LockScreen,
    ScreenOverlay,
}
