using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shell;

namespace Glance;

public partial class WelcomeWindow : Window
{
    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int key, ref int value, int size);

    internal WelcomeWindow()
    {
        InitializeComponent();
        WidgetFeedback.AttachTypography(this);
        SourceInitialized += (_,_) =>
        {
            if (!OperatingSystem.IsWindowsVersionAtLeast(10,0,22621) || SystemParameters.HighContrast) return;
            var hwnd = new WindowInteropHelper(this).Handle;
            int rounded = 2, acrylic = 3, dark = 1;
            DwmSetWindowAttribute(hwnd,33,ref rounded,4);
            DwmSetWindowAttribute(hwnd,20,ref dark,4);
            if (DwmSetWindowAttribute(hwnd,38,ref acrylic,4) != 0) return;
            var chrome = (WindowChrome)WindowChrome.GetWindowChrome(this).Clone();
            chrome.GlassFrameThickness = new Thickness(-1);
            WindowChrome.SetWindowChrome(this,chrome);
            Surface.CornerRadius = new CornerRadius(8);
            Surface.Background = new SolidColorBrush(Color.FromArgb(184,13,28,50));
        };
        Loaded += (_,_) =>
        {
            StartButton.Focus();
            if (!SystemParameters.ClientAreaAnimation) return;
            Mark.BeginAnimation(OpacityProperty,DeviceTile.Ease(0,1,270));
            Zoom.BeginAnimation(ScaleTransform.ScaleXProperty,DeviceTile.Ease(.84,1,390));
            Zoom.BeginAnimation(ScaleTransform.ScaleYProperty,DeviceTile.Ease(.84,1,390));
        };
    }

    private void DragCard(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed && !StartButton.IsMouseOver) DragMove();
    }

    private void Start(object sender, RoutedEventArgs e) => DialogResult = true;
}
