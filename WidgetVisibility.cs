using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;

namespace Glance;

public partial class MainWindow
{
    private readonly DispatcherTimer visibilityCheck = new(DispatcherPriority.Background)
        { Interval = TimeSpan.FromSeconds(1) };

    [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr hwnd,out Bounds bounds);
    [DllImport("user32.dll")] private static extern bool ClientToScreen(IntPtr hwnd,ref Pixel point);
    [DllImport("user32.dll")] private static extern IntPtr WindowFromPoint(Pixel point);
    [DllImport("user32.dll")] private static extern IntPtr GetAncestor(IntPtr hwnd,int flags);

    // Only pause behind one visible, non-layered client. Ignore frame shadows and the desktop.
    private bool Covered(Window view)
    {
        if (!view.IsVisible || view.WindowState == WindowState.Minimized) return true;
        var hwnd = new WindowInteropHelper(view).Handle;
        if (!GetWindowRect(hwnd,out var r)) return false;
        var center = new Pixel(r.Left+r.Width/2,r.Top+r.Height/2);
        var cover = GetAncestor(WindowFromPoint(center),2);
        if (cover == IntPtr.Zero || cover == hwnd || cover == desktop || !IsWindowVisible(cover)
            || (GetWindowLongW(cover,ExtendedStyle) & 0x80020) != 0
            || !GetClientRect(cover,out var client)) return false;
        Pixel origin = default;
        return ClientToScreen(cover,ref origin) && origin.X <= r.Left && origin.Y <= r.Top
            && origin.X+client.Width >= r.Right && origin.Y+client.Height >= r.Bottom;
    }

    private void SyncMotion()
    {
        bool stopped = closed || desktopStopped || suspended || locked;
        visibilityCheck.IsEnabled = !stopped && (clockView != null || weatherView != null);
        if (clockView != null) clockView.PauseClock(stopped || Covered(clockView));
        if (weatherView != null) weatherView.PauseSky(stopped || Covered(weatherView));
    }
}
