using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Glance;

internal static class WidgetFeedback
{
    internal static TextFormattingMode Formatting(double scale, int shortEdge) =>
        scale <= 1.25 || (shortEdge <= 1080 && scale < 1.5)
            ? TextFormattingMode.Display : TextFormattingMode.Ideal;

    // Reference desktop is 1536 x 960 DIPs. Keep a floor for small text.
    internal static double ScreenScale(double shortEdgeDip) =>
        Math.Clamp(shortEdgeDip / 960, .65, 1);

    internal static double CardScale(Window window) =>
        ((FrameworkElement)window.Content).LayoutTransform.Value.M11;

    internal static void SetSize(Window window, double width, double height)
    {
        var root = (FrameworkElement)window.Content;
        root.Width = width;
        root.Height = height;
        var edge = PresentationSource.FromVisual(window) is HwndSource source
            ? MainWindow.ShortEdge(MainWindow.TextMonitor(source.Handle)) / VisualTreeHelper.GetDpi(window).DpiScaleX
            : Math.Min(SystemParameters.PrimaryScreenWidth, SystemParameters.PrimaryScreenHeight);
        var scale = ScreenScale(edge);
        if (CardScale(window) != scale)
            root.LayoutTransform = scale == 1 ? Transform.Identity : new ScaleTransform(scale, scale);
        window.Width = width * scale;
        window.Height = height * scale;
    }

    internal static void AttachTypography(Window window, bool widget = false)
    {
        window.UseLayoutRounding = true;
        window.SnapsToDevicePixels = true;
        TextOptions.SetTextRenderingMode(window, window.AllowsTransparency
            ? TextRenderingMode.Grayscale : TextRenderingMode.Auto);
        TextOptions.SetTextHintingMode(window, TextHintingMode.Fixed);
        // WPF owns per-monitor scaling. Only change how glyph advances are fitted.
        IntPtr monitor = IntPtr.Zero;
        void Update(bool force)
        {
            if (PresentationSource.FromVisual(window) is not HwndSource source) return;
            var current = MainWindow.TextMonitor(source.Handle);
            if (!force && monitor == current) return;
            monitor = current;
            var dpi = VisualTreeHelper.GetDpi(window);
            TextOptions.SetTextFormattingMode(window, Formatting(dpi.PixelsPerDip, MainWindow.ShortEdge(monitor)));
            if (widget && window.Content is FrameworkElement root &&
                double.IsFinite(root.Width) && double.IsFinite(root.Height))
                SetSize(window, root.Width, root.Height);
        }
        window.SourceInitialized += (_,_) =>
        {
            Update(true);
            if (PresentationSource.FromVisual(window) is HwndSource source)
                source.AddHook((IntPtr h,int msg,IntPtr w,IntPtr l,ref bool handled) =>
                {
                    if (msg == 0x7E) window.Dispatcher.InvokeAsync(() => Update(true));
                    return IntPtr.Zero;
                });
        };
        window.LocationChanged += (_,_) => Update(false);
        window.DpiChanged += (_,_) => window.Dispatcher.InvokeAsync(() => Update(true));
    }

    // Animate only the content. Keep the native window, blur and resize hit areas fixed.
    internal static void Attach(Window window, UIElement content)
    {
        AttachTypography(window, widget: true);

        var scale = new ScaleTransform();
        content.RenderTransformOrigin = new Point(.5,.5);
        content.RenderTransform = scale;

        void Resize(double target, int duration, double? start = null)
        {
            double from = start ?? scale.ScaleX;
            scale.ScaleX = scale.ScaleY = target;
            var transition = Animation(from,target,duration);
            scale.BeginAnimation(ScaleTransform.ScaleXProperty,transition);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty,transition);
        }

        window.IsVisibleChanged += (_,e) =>
        {
            if (e.NewValue is true) Resize(1,220,.983);
            else Resize(1,0);
        };
        window.GotMouseCapture += (_,e) =>
        {
            if (e.OriginalSource == window)
                Resize(.989,95);
        };
        window.LostMouseCapture += (_,e) =>
        {
            if (e.OriginalSource == window) Resize(1,165);
        };
    }

    private static DoubleAnimation? Animation(double from,double to,int duration) =>
        SystemParameters.ClientAreaAnimation && duration > 0 && Math.Abs(from-to) > .0001
            ? DeviceTile.Ease(from,to,duration) : null;

    internal static void Fade(UIElement element,double target,int duration)
    {
        double from = element.Opacity;
        element.Opacity = target;
        element.BeginAnimation(UIElement.OpacityProperty,Animation(from,target,duration));
    }

    internal static void Reveal(UIElement content, double horizontal = 0)
    {
        if (!SystemParameters.ClientAreaAnimation) return;
        content.BeginAnimation(UIElement.OpacityProperty,DeviceTile.Ease(.78,1,165));
        if (horizontal == 0) return;
        var slide = new TranslateTransform();
        content.RenderTransform = slide;
        slide.BeginAnimation(TranslateTransform.XProperty,DeviceTile.Ease(horizontal,0,190));
    }
}
