using System.Windows;
using System.Windows.Interop;

namespace AppUsageTracker.Services;

/// <summary>显示器信息：设备名用于持久化，矩形为物理像素坐标，供全屏桌布精确覆盖目标屏幕。</summary>
public sealed record ScreenInfo(
    string DeviceName,
    bool IsPrimary,
    int Left,
    int Top,
    int Width,
    int Height);

/// <summary>显示器枚举与按设备名解析；系统实现走 WinForms Screen，测试可注入假实现。</summary>
public interface IScreenProvider
{
    IReadOnlyList<ScreenInfo> GetScreens();

    /// <summary>解析桌布目标屏幕：全部标记返回所有屏幕，指定设备存在返回该屏，否则回退主屏；无屏幕返回空。</summary>
    IReadOnlyList<ScreenInfo> ResolveOverlayScreens(string? deviceName);
}

public sealed class ScreenProvider : IScreenProvider
{
    /// <summary>桌布显示屏幕设置中表示「全部屏幕」的保留值。</summary>
    public const string AllScreensDeviceName = "*";

    public IReadOnlyList<ScreenInfo> GetScreens() =>
        System.Windows.Forms.Screen.AllScreens
            .Select(screen =>
            {
                var bounds = screen.Bounds;
                return new ScreenInfo(
                    screen.DeviceName,
                    screen.Primary,
                    bounds.Left,
                    bounds.Top,
                    bounds.Width,
                    bounds.Height);
            })
            .OrderByDescending(screen => screen.IsPrimary)
            .ThenBy(screen => screen.Left)
            .ThenBy(screen => screen.Top)
            .ToList();

    public IReadOnlyList<ScreenInfo> ResolveOverlayScreens(string? deviceName) =>
        ResolveScreens(GetScreens(), deviceName);

    /// <summary>纯解析逻辑：全部标记返回全部屏幕；已保存设备存在则用它，否则回退主屏、再回退首个屏幕。</summary>
    public static IReadOnlyList<ScreenInfo> ResolveScreens(
        IReadOnlyList<ScreenInfo> screens,
        string? deviceName)
    {
        if (screens.Count == 0)
        {
            return [];
        }

        if (string.Equals(deviceName, AllScreensDeviceName, StringComparison.Ordinal))
        {
            return screens;
        }

        if (!string.IsNullOrWhiteSpace(deviceName))
        {
            var matched = screens.FirstOrDefault(screen =>
                string.Equals(screen.DeviceName, deviceName, StringComparison.OrdinalIgnoreCase));
            if (matched is not null)
            {
                return [matched];
            }
        }

        return [screens.FirstOrDefault(screen => screen.IsPrimary) ?? screens[0]];
    }

    /// <summary>
    /// 把已创建句柄的窗口按物理像素放到目标屏幕，避免多屏不同 DPI 缩放时 DIP 换算偏移；
    /// 不改动窗口 Z 序（SWP_NOZORDER），保持置顶窗口仍在最前。
    /// </summary>
    public static void ApplyWindowBounds(Window window, ScreenInfo screen)
    {
        var handle = new WindowInteropHelper(window).Handle;
        if (handle == nint.Zero)
        {
            return;
        }

        NativeMethods.SetWindowPos(
            handle,
            nint.Zero,
            screen.Left,
            screen.Top,
            screen.Width,
            screen.Height,
            NativeMethods.SwpNoZOrder | NativeMethods.SwpNoActivate);
    }
}
