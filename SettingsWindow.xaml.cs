
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Glance;

public partial class SettingsWindow : Window
{
    private readonly MainWindow widget;
    private bool? lightTheme;

    internal SettingsWindow(MainWindow widget)
    {
        this.widget = widget;
        InitializeComponent();
        MaxHeight = SystemParameters.WorkArea.Height;
        WidgetFeedback.AttachTypography(this);
        BuildLabel.Text = $"Versi {Updates.Version}";
        CheckUpdates.Visibility = Updates.Available ? Visibility.Visible : Visibility.Collapsed;
        Updates.Changed += ShowUpdateState;
        Closed += (_,_) => Updates.Changed -= ShowUpdateState;
        ShowUpdateState();
    }

    private void ShowUpdateState() => UpdateState.Text = Updates.Status;

    private async void CheckNow(object sender,RoutedEventArgs e)
    {
        CheckUpdates.IsEnabled = false;
        try { await Updates.Check(); }
        finally { CheckUpdates.IsEnabled = true; }
    }

    internal void SetValues(WidgetSettings settings, bool battery, bool calendar, bool canHide,
        bool weather, bool clock, bool light, bool login, bool loginEnabled)
    {
        Twelve.IsChecked = settings.Use12Hour;
        Seconds.IsChecked = settings.ShowSecondsHand;
        Celsius.IsChecked = !widget.UseFahrenheit;
        Fahrenheit.IsChecked = widget.UseFahrenheit;
        AutoWeather.IsChecked = widget.AutoWeather;
        LocationNote.Text = widget.LocationNote;
        CityName.Text = widget.ManualCity?.Name ?? "Pilih kota…";
        ShowBattery.IsEnabled = canHide;
        ShowBattery.IsChecked = battery;
        ShowClock.IsChecked = clock;
        ShowWeather.IsChecked = weather;
        ShowCalendar.IsChecked = calendar;
        if (lightTheme != light)
        {
            lightTheme = light;
            Resources["Ink"] = light ? Brushes.Black : Brushes.White;
            Resources["Base"] = new SolidColorBrush(light ? Color.FromRgb(241,242,246) : Color.FromRgb(29,31,37));
            Resources["Card"] = light ? Brushes.White : new SolidColorBrush(Color.FromRgb(45,47,54));
            Resources["Chip"] = new SolidColorBrush(light ? Color.FromRgb(232,233,239) : Color.FromRgb(66,69,78));
        }
        (settings.FollowWindowsTheme ? SystemTheme : light ? Light : Dark).IsChecked = true;
        Login.IsEnabled = loginEnabled;
        Login.IsChecked = login;
    }

    private void CityClick(object sender, RoutedEventArgs e) => widget.ChooseCity(sender, e);
    internal void Sync() => widget.SyncSettings(this);

    private void SlideSwitch(object sender, RoutedEventArgs e)
    {
        var toggle = (CheckBox)sender;
        if (!toggle.IsLoaded || toggle.Template.FindName("Knob", toggle) is not FrameworkElement knob) return;
        if (knob.RenderTransform is not TranslateTransform { IsFrozen: false } slide)
            knob.RenderTransform = slide = new TranslateTransform();
        var target = toggle.IsChecked == true ? 17d : 0d;
        var from = slide.X;
        slide.X = target;
        slide.BeginAnimation(TranslateTransform.XProperty,
            e.RoutedEvent != LoadedEvent && SystemParameters.ClientAreaAnimation
            ? DeviceTile.Ease(from, target, 180) : null);
    }

    private void Choice(object sender, RoutedEventArgs e)
    {
        var option = (RadioButton)sender;
        widget.SetOption(option.GroupName, int.Parse((string)option.Tag));
    }

    private void Toggle(object sender, RoutedEventArgs e)
    {
        var option = (CheckBox)sender;
        widget.SetOption((string)option.Tag, option.IsChecked == true ? 1 : 0);
    }

    private void Reset(object sender, RoutedEventArgs e) => widget.SetOption("reset", 0);
    private void Done(object sender, RoutedEventArgs e) => Close();
}
