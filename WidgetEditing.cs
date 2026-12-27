using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Glance;

public partial class EditLayer : UserControl
{
    public EditLayer() => InitializeComponent();
}

public partial class MainWindow
{
    private bool editing;
    private readonly Dictionary<Window,EditLayer> editLayers = new();
    private readonly HashSet<Window> removing = new();

    private void AttachEditor(Window window)
    {
        var content = (UIElement)window.Content;
        window.Content = null;
        var wrapper = new Grid();
        wrapper.Children.Add(content);
        var layer = new EditLayer { Visibility = editing ? Visibility.Visible : Visibility.Collapsed };
        wrapper.Children.Add(layer);
        window.Content = wrapper;
        editLayers[window] = layer;
        layer.Done.Click += (_,_) => SetEditing(false);
        layer.Remove.Click += (_,_) =>
        {
            if (window == this) SetBattery(false);
            else if (window == calendar) SetCalendar(false);
            else if (window == weatherView) SetWeather(false);
            else if (window == clockView) SetClock(false);
        };
        window.Closed += (_,_) =>
        {
            editLayers.Remove(window);
            removing.Remove(window);
            EndPreview(window);
        };
    }

    private void ToggleEditing(object sender, RoutedEventArgs e) => SetEditing(!editing);

    private void SetEditing(bool enabled)
    {
        editing = enabled;
        EditItem.Header = enabled ? "Selesai mengatur" : "Atur widget";
        foreach (var layer in editLayers.Values)
        {
            layer.Visibility = enabled ? Visibility.Visible : Visibility.Collapsed;
            if (enabled) WidgetFeedback.Reveal(layer);
        }
        UpdateResizeGrip();
    }

    private static readonly DependencyProperty CardOpacityProperty = DependencyProperty.RegisterAttached(
        "CardOpacity",typeof(double),typeof(MainWindow),new PropertyMetadata(1d,(d,e) =>
        {
            var window = (Window)d;
            window.Opacity = (double)e.NewValue;
            if (window is MainWindow main) main.UpdateBlurOpacity();
            if (window is CalendarWindow calendar) calendar.UpdateBlurOpacity();
        }));

    private void UpdateBlurOpacity() => frost.SetOpacity(Opacity * Panel.Opacity);

    private bool CardShown(Window? window) => window != null && !removing.Contains(window);

    private void DismissCard(Window? window)
    {
        if (window == null || !removing.Add(window)) return;
        if (!SystemParameters.ClientAreaAnimation || !window.IsVisible || restoring || desktopStopped)
        {
            window.Close();
            return;
        }
        settingsWindow?.Sync();
        window.IsHitTestVisible = false;
        var fade = DeviceTile.Ease(window.Opacity,0,230);
        fade.FillBehavior = FillBehavior.HoldEnd;
        fade.Completed += (_,_) =>
        {
            if (removing.Remove(window)) window.Close();
        };
        window.BeginAnimation(CardOpacityProperty,fade);
    }

    private void KeepCard(Window window)
    {
        if (!removing.Remove(window)) return;
        window.BeginAnimation(CardOpacityProperty,null);
        window.IsHitTestVisible = true;
        settingsWindow?.Sync();
    }
}

public partial class CalendarWindow
{
    internal void UpdateBlurOpacity() => glass.SetOpacity(Opacity * Surface.Opacity);
}