using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using AppUsageTracker.Models;
using AppUsageTracker.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AppUsageTracker.ViewModels;

/// <summary>
/// 定时器独立页面与桌面倒计时面板的状态与命令。
/// 设置修改即时生效并持久化；面板窗口由本 ViewModel 持有，随倒计时运行状态显隐。
/// </summary>
public partial class TimerViewModel : ObservableObject
{
    private const int MaxDurationSeconds = 99 * 3600 + 59 * 60 + 59;

    private readonly AppRuntime _runtime;
    private readonly CountdownTimerService _service;
    private readonly IScreenProvider _screens;
    private readonly Dispatcher _dispatcher;
    private bool _isLoading;
    private Views.CountdownPanelWindow? _panel;
    private Thickness _panelPadding = new(14, 10, 14, 10);

    /// <summary>面板数字字体：与 CountdownPanelWindow 数字 TextBlock 的 FontFamily/FontWeight 保持一致，供精确测宽。</summary>
    private static readonly Typeface PanelDigitsTypeface = new(
        SystemFonts.MessageFontFamily, FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);

    public TimerViewModel(
        AppRuntime runtime,
        CountdownTimerService service,
        IScreenProvider? screenProvider = null)
    {
        _runtime = runtime;
        _service = service;
        _screens = screenProvider ?? new ScreenProvider();
        _dispatcher = Application.Current?.Dispatcher ?? Dispatcher.CurrentDispatcher;
        _service.Changed += OnServiceChanged;
        LocalizationService.LanguageChanged += (_, _) =>
        {
            EndActionOptions = BuildEndActionOptions();
            RefreshScreenOptions();
        };
        Load();
        RefreshScreenOptions();
        RefreshState();
    }

    [ObservableProperty]
    private IReadOnlyList<OptionItem> _endActionOptions = BuildEndActionOptions();

    /// <summary>全屏桌布可选屏幕：值为设备名（稳定标识），标签随分辨率与主屏状态本地化。</summary>
    [ObservableProperty]
    private IReadOnlyList<OptionItem> _screenOptions = [];

    /// <summary>全屏桌布显示屏幕的设备名；空或设备不存在时运行时回退主屏。</summary>
    [ObservableProperty]
    private string _overlayScreen = string.Empty;

    [ObservableProperty]
    private int _durationHours;

    [ObservableProperty]
    private int _durationMinutes = 25;

    [ObservableProperty]
    private int _durationSeconds;

    [ObservableProperty]
    private bool _showPanel = true;

    [ObservableProperty]
    private int _panelWidth = 220;

    [ObservableProperty]
    private int _panelHeight = 80;

    [ObservableProperty]
    private int _panelTextSize = 32;

    [ObservableProperty]
    private int _panelTextOpacity = 100;

    [ObservableProperty]
    private int _panelBaseOpacity = 90;

    [ObservableProperty]
    private int _overlayOpacity = 50;

    [ObservableProperty]
    private int _overlayFontSize = 22;

    [ObservableProperty]
    private TimerEndAction _endAction = TimerEndAction.LockScreen;

    [ObservableProperty]
    private string _remainingText = "00:00";

    [ObservableProperty]
    private bool _isTimerActive;

    [ObservableProperty]
    private bool _isTimerPaused;

    [ObservableProperty]
    private string _validationMessage = string.Empty;

    /// <summary>时/分/秒合成的总秒数。</summary>
    public int TotalSeconds => DurationHours * 3600 + DurationMinutes * 60 + DurationSeconds;

    /// <summary>结束动作为全屏桌布时才显示桌布透明度设置行。</summary>
    public bool IsOverlayAction => EndAction == TimerEndAction.ScreenOverlay;

    /// <summary>面板文字不透明度（0.2–1.0），供面板文字层 Opacity 绑定。</summary>
    public double PanelTextOpacityFraction => Math.Clamp(PanelTextOpacity, 20, 100) / 100.0;

    /// <summary>面板底板不透明度（0–1.0），供面板底板层 Opacity 绑定。</summary>
    public double PanelBaseOpacityFraction => Math.Clamp(PanelBaseOpacity, 0, 100) / 100.0;

    /// <summary>桌布底板不透明度（0.1–1.0），供桌布背景层 Opacity 绑定。</summary>
    public double OverlayOpacityFraction => Math.Clamp(OverlayOpacity, 10, 100) / 100.0;

    /// <summary>桌布主提示文字字号（12–96），供桌布标题 TextBlock 绑定。</summary>
    public double OverlayTitleFontSize => Math.Clamp(OverlayFontSize, 12, 96);

    /// <summary>桌布关闭提示字号：按主提示字号 14/22 比例缩放，保持主次层级。</summary>
    public double OverlayHintFontSize => Math.Clamp(Math.Round(OverlayTitleFontSize * 14.0 / 22.0), 8, 64);

    /// <summary>剩余时间字号：取「文字大小」设置与按面板宽度可容纳字号的较小值，窄面板不折行。</summary>
    public double PanelFontSize
    {
        get
        {
            var horizontal = PanelWidth < 120 ? 8 : 14;
            var available = Math.Max(0, PanelWidth - horizontal * 2);
            var fit = Math.Clamp(available / MeasureRemainingEm(), 8, 96);
            return Math.Min(Math.Clamp(PanelTextSize, 12, 96), fit);
        }
    }

    /// <summary>面板状态文字字号：按实际数字字号 0.42 比例缩放，保持主次层级。</summary>
    public double PanelStatusFontSize => Math.Clamp(Math.Round(PanelFontSize * 0.42), 8, 40);

    /// <summary>面板内边距：窄面板收紧左右留白，给数字让出可用宽度。</summary>
    public Thickness PanelPadding => _panelPadding;

    /// <summary>上次拖拽保存的面板位置；null 时窗口使用默认位置。</summary>
    public double? SavedPanelLeft => _runtime.Settings.TimerPanelLeft;

    /// <summary>上次拖拽保存的面板位置；null 时窗口使用默认位置。</summary>
    public double? SavedPanelTop => _runtime.Settings.TimerPanelTop;

    partial void OnDurationHoursChanged(int value) => ApplyIfNotLoading();
    partial void OnDurationMinutesChanged(int value) => ApplyIfNotLoading();
    partial void OnDurationSecondsChanged(int value) => ApplyIfNotLoading();
    partial void OnShowPanelChanged(bool value) => ApplyIfNotLoading();
    partial void OnPanelWidthChanged(int value)
    {
        UpdatePanelPadding();
        NotifyPanelFontSizes();
        ApplyIfNotLoading();
    }
    partial void OnPanelHeightChanged(int value) => ApplyIfNotLoading();
    partial void OnPanelTextSizeChanged(int value)
    {
        NotifyPanelFontSizes();
        ApplyIfNotLoading();
    }
    partial void OnPanelTextOpacityChanged(int value)
    {
        OnPropertyChanged(nameof(PanelTextOpacityFraction));
        ApplyIfNotLoading();
    }
    partial void OnPanelBaseOpacityChanged(int value)
    {
        OnPropertyChanged(nameof(PanelBaseOpacityFraction));
        ApplyIfNotLoading();
    }
    partial void OnOverlayOpacityChanged(int value)
    {
        OnPropertyChanged(nameof(OverlayOpacityFraction));
        ApplyIfNotLoading();
    }
    partial void OnOverlayScreenChanged(string value) => ApplyIfNotLoading();
    partial void OnOverlayFontSizeChanged(int value)
    {
        OnPropertyChanged(nameof(OverlayTitleFontSize));
        OnPropertyChanged(nameof(OverlayHintFontSize));
        ApplyIfNotLoading();
    }
    partial void OnEndActionChanged(TimerEndAction value)
    {
        OnPropertyChanged(nameof(IsOverlayAction));
        if (value == TimerEndAction.ScreenOverlay)
        {
            // 打开桌布设置时刷新显示器列表，容纳运行期间插拔或调整的屏幕。
            RefreshScreenOptions();
        }

        ApplyIfNotLoading();
    }

    [RelayCommand]
    private void StartTimer()
    {
        if (!TryValidateNumericSettings(out var message))
        {
            ValidationMessage = message;
            return;
        }

        ValidationMessage = string.Empty;
        _service.Start(TimeSpan.FromSeconds(TotalSeconds));
        RefreshState();
    }

    [RelayCommand]
    private void PauseTimer()
    {
        if (_service.IsRunning)
        {
            _service.Pause();
        }
        else
        {
            _service.Resume();
        }

        RefreshState();
    }

    [RelayCommand]
    private void StopTimer()
    {
        _service.Stop();
        RefreshState();
    }

    /// <summary>倒计时结束时由 App 调用：按设置解析桌布目标屏幕（全部/指定屏/回退主屏）。</summary>
    public IReadOnlyList<ScreenInfo> ResolveOverlayScreens() =>
        _screens.ResolveOverlayScreens(_runtime.Settings.TimerOverlayScreen);

    /// <summary>面板拖拽结束后由窗口调用：夹取到虚拟屏幕内并持久化。</summary>
    public void SavePanelPosition(double left, double top)
    {
        var settings = _runtime.Settings;
        settings.TimerPanelLeft = Math.Clamp(left, SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth - PanelWidth);
        settings.TimerPanelTop = Math.Clamp(top, SystemParameters.VirtualScreenTop, SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight - 40);
        _ = PersistAsync();
    }

    private void OnServiceChanged()
    {
        _dispatcher.BeginInvoke(RefreshState);
    }

    private void RefreshState()
    {
        IsTimerActive = _service.IsActive;
        IsTimerPaused = _service.IsPaused;
        RemainingText = FormatRemaining(_service.Remaining);
        UpdatePanelPadding();
        NotifyPanelFontSizes();
        UpdatePanelVisibility();
    }

    private static string FormatRemaining(TimeSpan remaining) =>
        remaining.TotalHours >= 1
            ? $"{(int)remaining.TotalHours}:{remaining.Minutes:D2}:{remaining.Seconds:D2}"
            : $"{remaining.Minutes:D2}:{remaining.Seconds:D2}";

    /// <summary>窄面板收紧左右内边距，给数字让出宽度；高度由「面板高度」设置与文字垂直居中承载。</summary>
    private void UpdatePanelPadding()
    {
        var horizontal = PanelWidth < 120 ? 8 : 14;
        var padding = new Thickness(horizontal, 10, horizontal, 10);
        if (padding != _panelPadding)
        {
            _panelPadding = padding;
            OnPropertyChanged(nameof(PanelPadding));
        }
    }

    private void NotifyPanelFontSizes()
    {
        OnPropertyChanged(nameof(PanelFontSize));
        OnPropertyChanged(nameof(PanelStatusFontSize));
    }

    /// <summary>剩余时间文本在 100px 字号下的实测宽度换算成 em；与面板数字 TextBlock 的字体/字重一致。</summary>
    private double MeasureRemainingEm()
    {
        var text = string.IsNullOrEmpty(RemainingText) ? "00:00" : RemainingText;
        var formatted = new FormattedText(
            text,
            CultureInfo.InvariantCulture,
            FlowDirection.LeftToRight,
            PanelDigitsTypeface,
            100,
            Brushes.Black,
            1);
        return Math.Max(formatted.WidthIncludingTrailingWhitespace / 100, 0.1);
    }

    private void UpdatePanelVisibility()
    {
        if (ShowPanel && _service.IsActive)
        {
            if (_panel is null)
            {
                _panel = new Views.CountdownPanelWindow { DataContext = this };
            }

            if (!_panel.IsVisible)
            {
                _panel.Show();
            }
        }
        else
        {
            _panel?.Hide();
        }
    }

    /// <summary>加载期间不触发即时生效，避免逐属性回写。</summary>
    private void ApplyIfNotLoading()
    {
        if (_isLoading)
        {
            return;
        }

        if (!TryValidateNumericSettings(out var message))
        {
            ValidationMessage = message;
            return;
        }

        ValidationMessage = string.Empty;
        var settings = _runtime.Settings;
        settings.TimerDurationSeconds = TotalSeconds;
        settings.TimerShowPanel = ShowPanel;
        settings.TimerPanelWidth = Math.Clamp(PanelWidth, 60, 480);
        settings.TimerPanelHeight = Math.Clamp(PanelHeight, 40, 400);
        settings.TimerPanelFontSize = Math.Clamp(PanelTextSize, 12, 96);
        settings.TimerPanelTextOpacity = Math.Clamp(PanelTextOpacity, 20, 100);
        settings.TimerPanelBaseOpacity = Math.Clamp(PanelBaseOpacity, 0, 100);
        settings.TimerOverlayOpacity = Math.Clamp(OverlayOpacity, 10, 100);
        settings.TimerOverlayScreen = OverlayScreen;
        settings.TimerOverlayFontSize = Math.Clamp(OverlayFontSize, 12, 96);
        settings.TimerEndAction = EndAction;
        _ = PersistAsync();
        UpdatePanelVisibility();
    }

    private bool TryValidateNumericSettings(out string message)
    {
        var invalidKey = DurationHours is < 0 or > 99 ? "Loc.Settings.Range.TimerHours"
            : DurationMinutes is < 0 or > 59 ? "Loc.Settings.Range.TimerMinutes"
            : DurationSeconds is < 0 or > 59 ? "Loc.Settings.Range.TimerSeconds"
            : TotalSeconds < 1 ? "Loc.Settings.Range.TimerTotal"
            : PanelWidth is < 60 or > 480 ? "Loc.Settings.Range.TimerPanelWidth"
            : PanelHeight is < 40 or > 400 ? "Loc.Settings.Range.TimerPanelHeight"
            : PanelTextSize is < 12 or > 96 ? "Loc.Settings.Range.TimerPanelTextSize"
            : PanelTextOpacity is < 20 or > 100 ? "Loc.Settings.Range.TimerTextOpacity"
            : PanelBaseOpacity is < 0 or > 100 ? "Loc.Settings.Range.TimerBaseOpacity"
            : OverlayOpacity is < 10 or > 100 ? "Loc.Settings.Range.TimerOverlayOpacity"
            : OverlayFontSize is < 12 or > 96 ? "Loc.Settings.Range.TimerOverlayFontSize"
            : null;
        message = invalidKey is null
            ? string.Empty
            : LocalizationService.T("Loc.Settings.InvalidNumber", LocalizationService.T(invalidKey));
        return invalidKey is null;
    }

    private static IReadOnlyList<OptionItem> BuildEndActionOptions() =>
    [
        new(TimerEndAction.LockScreen, LocalizationService.T("Loc.Timer.Action.LockScreen")),
        new(TimerEndAction.ScreenOverlay, LocalizationService.T("Loc.Timer.Action.ScreenOverlay")),
    ];

    /// <summary>刷新可选择的显示器列表；已保存设备不存在或为空时选中主屏（不触发回写）。</summary>
    private void RefreshScreenOptions()
    {
        var screens = _screens.GetScreens();
        var options = new List<OptionItem>();
        if (screens.Count > 0)
        {
            options.Add(new OptionItem(
                ScreenProvider.AllScreensDeviceName,
                LocalizationService.T("Loc.Timer.Screen.All")));
        }

        options.AddRange(screens.Select((screen, index) =>
            new OptionItem(screen.DeviceName, FormatScreenLabel(screen, index))));
        ScreenOptions = options;

        var isAllScreens = string.Equals(
            OverlayScreen,
            ScreenProvider.AllScreensDeviceName,
            StringComparison.Ordinal);
        var matchesScreen = screens.Any(screen =>
            string.Equals(screen.DeviceName, OverlayScreen, StringComparison.OrdinalIgnoreCase));
        if (!isAllScreens && !matchesScreen)
        {
            var primary = ScreenProvider.ResolveScreens(screens, null).FirstOrDefault();
            if (primary is not null)
            {
                SetOverlayScreenSilently(primary.DeviceName);
            }
        }
    }

    private void SetOverlayScreenSilently(string deviceName)
    {
        var previous = _isLoading;
        _isLoading = true;
        try
        {
            OverlayScreen = deviceName;
        }
        finally
        {
            _isLoading = previous;
        }
    }

    private static string FormatScreenLabel(ScreenInfo screen, int index)
    {
        var name = screen.IsPrimary
            ? LocalizationService.T("Loc.Timer.Screen.Primary")
            : LocalizationService.T("Loc.Timer.Screen.Numbered", index + 1);
        return LocalizationService.T("Loc.Timer.Screen.Label", name, screen.Width, screen.Height);
    }

    private async Task PersistAsync()
    {
        try
        {
            await _runtime.SaveSettingsAsync();
        }
        catch (Exception exception)
        {
            AppLogger.Debug($"定时器设置保存失败：{exception.Message}");
        }
    }

    private void Load()
    {
        _isLoading = true;
        try
        {
            var settings = _runtime.Settings;
            // 旧配置一次性迁移：总分钟 → 总秒；整窗不透明度 → 文字/底板不透明度。
            // 旧 JSON 不含 TimerDurationSeconds，反序列化会落到模型默认值（非 0），
            // 故只能以「旧字段 > 0」判定旧配置；新配置旧字段恒 0，不会误迁移。
            if (settings.TimerDurationMinutes > 0)
            {
                settings.TimerDurationSeconds = Math.Clamp(settings.TimerDurationMinutes, 1, 600) * 60;
                settings.TimerDurationMinutes = 0;
            }

            if (settings.TimerPanelOpacity > 0)
            {
                settings.TimerPanelTextOpacity = Math.Clamp(settings.TimerPanelOpacity, 20, 100);
                settings.TimerPanelBaseOpacity = Math.Clamp(settings.TimerPanelOpacity, 0, 100);
                settings.TimerPanelOpacity = 0;
            }

            var total = Math.Clamp(settings.TimerDurationSeconds, 1, MaxDurationSeconds);
            DurationHours = total / 3600;
            DurationMinutes = total % 3600 / 60;
            DurationSeconds = total % 60;
            ShowPanel = settings.TimerShowPanel;
            PanelWidth = Math.Clamp(settings.TimerPanelWidth, 60, 480);
            PanelHeight = Math.Clamp(settings.TimerPanelHeight, 40, 400);
            PanelTextSize = Math.Clamp(settings.TimerPanelFontSize, 12, 96);
            PanelTextOpacity = Math.Clamp(settings.TimerPanelTextOpacity, 20, 100);
            PanelBaseOpacity = Math.Clamp(settings.TimerPanelBaseOpacity, 0, 100);
            OverlayOpacity = Math.Clamp(settings.TimerOverlayOpacity, 10, 100);
            OverlayScreen = settings.TimerOverlayScreen ?? string.Empty;
            OverlayFontSize = Math.Clamp(settings.TimerOverlayFontSize, 12, 96);
            EndAction = settings.TimerEndAction;
        }
        finally
        {
            _isLoading = false;
        }
    }
}