using System.Windows;
using System.Windows.Input;
using AppUsageTracker.Services;

namespace AppUsageTracker.Views;

/// <summary>倒计时结束的全屏置顶桌布：覆盖指定屏幕（默认主屏），底板透明度绑定设置、文字不透明，仅 Esc 关闭。</summary>
public partial class TimerOverlayWindow : Window
{
    private readonly ScreenInfo? _screen;

    public TimerOverlayWindow(ScreenInfo? screen = null)
    {
        InitializeComponent();
        _screen = screen;
        if (screen is null)
        {
            Left = 0;
            Top = 0;
            Width = SystemParameters.PrimaryScreenWidth;
            Height = SystemParameters.PrimaryScreenHeight;
        }
        else
        {
            // 先用 DIP 坐标落位减少首帧跳动，句柄创建后按物理像素精确覆盖目标屏幕。
            Left = screen.Left;
            Top = screen.Top;
            Width = screen.Width;
            Height = screen.Height;
        }

        Loaded += OnLoaded;
        PreviewKeyDown += OnPreviewKeyDown;
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        if (_screen is not null)
        {
            ScreenProvider.ApplyWindowBounds(this, _screen);
        }
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (_screen is not null)
        {
            ScreenProvider.ApplyWindowBounds(this, _screen);
        }
    }

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            e.Handled = true;
            Close();
        }
    }
}
