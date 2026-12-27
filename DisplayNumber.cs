using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Glance;

// WPF retains the outline between text, size and DPI changes.
internal sealed class DisplayNumber : Control
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(nameof(Text),
        typeof(string),typeof(DisplayNumber),new FrameworkPropertyMetadata("",
            FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));
    public string Text { get => (string)GetValue(TextProperty); set => SetValue(TextProperty,value); }

    private FormattedText Format() => new(Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
        new Typeface(FontFamily, FontStyle, FontWeight, FontStretch), FontSize, Foreground,
        VisualTreeHelper.GetDpi(this).PixelsPerDip);

    protected override Size MeasureOverride(Size constraint)
    {
        var line = Format();
        return new Size(line.Width,line.Height);
    }

    protected override void OnRender(DrawingContext dc)
    {
        if (string.IsNullOrEmpty(Text) || ActualWidth <= 0) return;
        var line = Format();
        if (line.Width > ActualWidth && ActualWidth > 0)
            line.SetFontSize(FontSize * ActualWidth / line.Width);
        dc.DrawGeometry(Foreground, null, line.BuildGeometry(new Point(0,(ActualHeight-line.Height)/2)));
    }
}
