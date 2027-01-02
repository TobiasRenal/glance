using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;


namespace Glance;

internal sealed partial class WeatherWindow
{
    private readonly Canvas atmosphere = new() { IsHitTestVisible = false };
    private readonly TranslateTransform drift = new();
    private readonly TranslateTransform distant = new();
    private DrawingVisualHost? lightning;

    private void StopSky()
    {
        drift.BeginAnimation(TranslateTransform.XProperty,null);
        drift.BeginAnimation(TranslateTransform.YProperty,null);
        distant.BeginAnimation(TranslateTransform.XProperty,null);
        lightning?.BeginAnimation(OpacityProperty,null);
        lightning = null;
        atmosphere.Children.Clear();
    }

    private bool paused;
    internal void PauseSky(bool value)
    {
        if (paused == value) return;
        paused = value;
        if (value) StopSky();
        else if (IsVisible) Draw();
    }

    private void AnimateSky()
    {
        StopSky();
        if (paused || data?.Current.Weather_code is not int code) return;
        double width = DesignWidth-2, height = DesignHeight-2;
        atmosphere.Clip = new RectangleGeometry(new Rect(0,0,width,height),23,23);
        bool moving = SystemParameters.ClientAreaAnimation && !stale;
        if (code == 0 || (code <= 2 && period == Daylight.Night)) AddSkyLight(width,height,code,moving);
        if (code is >= 1 and <= 3 or >= 95)
        {
            AddClouds(width,height,code,moving);
            if (code < 95) return;
            if (moving) AddLightning(width,height);
        }
        if (!moving || code == 0) return;
        bool snow = code is 71 or 73 or 75 or 77 or 85 or 86;
        bool wet = code >= 51;
        var art = new DrawingGroup();
        var random = new Random(103);
        using (var dc = art.Open())
        {
            if (wet)
            {
                var tint = new SolidColorBrush(Color.FromArgb(77,255,255,255));
                var pen = new Pen(tint,1.25);
                var drops = new StreamGeometry();
                using (var path = drops.Open())
                {
                    // Repeat the same diagonal strip so the loop has no visible reset.
                    for (int i=0; i<width/(snow ? 15 : 10);i++)
                    {
                        double x = random.NextDouble()*(width+128);
                        double y = random.NextDouble()*100;
                        double length = 5+random.NextDouble()*10;
                        for (int band=-1;band<=height/100;band++)
                        {
                            var p = new Point(x-16*band,y+100*band);
                            path.BeginFigure(p,snow,snow);
                            if (snow)
                            {
                                var radius = new Size(1.7,1.7);
                                path.ArcTo(p+new Vector(3.4,0),radius,0,false,SweepDirection.Clockwise,true,false);
                                path.ArcTo(p,radius,0,false,SweepDirection.Clockwise,true,false);
                            }
                            else path.LineTo(p+new Vector(-length*.16,length),true,false);
                        }
                    }
                }
                drops.FillRule = FillRule.Nonzero;
                dc.DrawGeometry(snow ? tint : null,snow ? null : pen,drops);
            }
            else
            {
                var cloud = new RadialGradientBrush(Color.FromArgb(46,255,255,255),Color.FromArgb(0,255,255,255));
                for(int i=0;i<6;i++)
                    dc.DrawEllipse(cloud,null,new Point(random.NextDouble()*width,random.NextDouble()*height),
                        65+random.Next(75),code is 45 or 48 ? 18 : 42);
            }
        }
        art.Freeze();
        var scene = new DrawingVisualHost(art) { RenderTransform=drift };
        atmosphere.Children.Add(scene);
        void Move(DependencyProperty axis,double start,double end)
        {
            var motion = new DoubleAnimation(start,end,TimeSpan.FromSeconds(!wet ? 12 : snow ? 5 : 2.2))
            {
                RepeatBehavior = RepeatBehavior.Forever, AutoReverse = !wet,
                EasingFunction = wet ? null : new SineEase { EasingMode=EasingMode.EaseInOut }
            };
            drift.BeginAnimation(axis,motion);
        }
        Move(TranslateTransform.XProperty,wet ? 0 : -32,wet ? -16 : 32);
        if (wet) Move(TranslateTransform.YProperty,0,100);
    }

    private void AddSkyLight(double width,double height,int code,bool moving)
    {
        var light = new DrawingGroup();
        bool night = period == Daylight.Night;
        using (var dc = light.Open())
        {
            var random = new Random(31);
            if (night)
            {
                for (int i=0;i<width*height/(code == 0 ? 1450 : 2400);i++)
                {
                    double r = .45+random.NextDouble()*.7;
                    dc.DrawEllipse(Brushes.White,null,new Point(random.NextDouble()*width,random.NextDouble()*height*.74),r,r);
                }
            }
            else
            {
                var glow = new RadialGradientBrush(Color.FromArgb(102,255,245,197),Color.FromArgb(0,255,244,180));
                double x = period is Daylight.Evening or Daylight.Dusk ? .78 : .26;
                dc.DrawEllipse(glow,null,new Point(width*x,period==Daylight.Day ? 0 : height*.72),width*.55,height*.72);
            }
        }
        light.Freeze();
        var layer = new DrawingVisualHost(light) { Opacity=night ? .48 : 1 };
        atmosphere.Children.Add(layer);
        if (night && moving)
            layer.BeginAnimation(OpacityProperty,new DoubleAnimation(.28,.58,TimeSpan.FromSeconds(4.5))
            { AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever,EasingFunction=new SineEase() });
    }

    private void AddClouds(double width,double height,int code,bool moving)
    {
        bool storm = code >= 95;
        var art = new DrawingGroup();
        using (var dc = art.Open())
        {
            var tint = storm ? Color.FromRgb(14,21,44) : Colors.White;
            var edge = Color.FromArgb(0,tint.R,tint.G,tint.B);
            tint.A = (byte)(storm ? 90 : NightIcon ? 22 : 90);
            var puff = new RadialGradientBrush(new GradientStopCollection
            {
                new(tint,0),new(tint,.4),new(edge,1)
            });
            var random = new Random(19);
            int count = code == 1 ? 2 : code == 2 ? 3 : 5;
            for(int i=0;i<count;i++)
            {
                double x = width*((i+.5)/count);
                double y = Math.Min(height,260)*(.08+(i%2)*.14+random.NextDouble()*.08);
                double size = Math.Min(width*.32,102)*(storm ? 1.12 : 1);
                for(int j=-2;j<=2;j++)
                {
                    double r = size*(.25+random.NextDouble()*.16);
                    dc.DrawEllipse(puff,null,new Point(x+j*size*.3,y+Math.Abs(j)*size*.085),r*1.52,r);
                }
            }
        }
        art.Freeze();
        var transform = storm ? distant : drift;
        var hostLayer = new DrawingVisualHost(CloudLayer(art,width,height)) { RenderTransform=transform };
        RenderOptions.SetBitmapScalingMode(hostLayer,BitmapScalingMode.Linear);
        atmosphere.Children.Add(hostLayer);
        if (!moving) return;
        transform.BeginAnimation(TranslateTransform.XProperty,new DoubleAnimation(-40,40,
            TimeSpan.FromSeconds(storm ? 9 : 16))
        { AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever,EasingFunction=new SineEase { EasingMode=EasingMode.EaseInOut } });
    }

    // Clouds have soft edges. Composite the gradients once, then move one small texture per layer.
    private static Drawing CloudLayer(DrawingGroup art,double width,double height)
    {
        const double padding = 48;
        var region = Rect.Intersect(art.Bounds,new Rect(-padding,0,width+2*padding,height));
        if (region.IsEmpty) return art;
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            dc.PushTransform(new TranslateTransform(-region.Left,-region.Top));
            dc.DrawDrawing(art);
            dc.Pop();
        }
        var bitmap = new RenderTargetBitmap((int)Math.Ceiling(region.Width/3),
            (int)Math.Ceiling(region.Height/3),32,32,PixelFormats.Pbgra32);
        bitmap.Render(visual);
        bitmap.Freeze();
        var image = new ImageDrawing(bitmap,region);
        image.Freeze();
        return image;
    }

    private void AddLightning(double width,double height)
    {
        var art = new DrawingGroup();
        using (var dc=art.Open())
        {
            var glow = new RadialGradientBrush(Color.FromArgb(155,203,218,255),Color.FromArgb(0,175,195,255));
            dc.DrawEllipse(glow,null,new Point(width*.65,height*.27),width*.43,height*.45);
            dc.PushTransform(new TranslateTransform(width*.66,height*.08));
            var bolt = Geometry.Parse("M0,0 L-13,26 -6,25 -19,46 -12,43 -26,78 -5,38 -12,41 2,21 -7,23 Z M-13,42 L-26,49 -24,53 -38,60 -26,52 -29,49 Z");
            dc.DrawGeometry(Brushes.AliceBlue,null,bolt);
            dc.Pop();
        }
        art.Freeze();
        lightning = new DrawingVisualHost(art) { Opacity=0 };
        atmosphere.Children.Add(lightning);
        var pulse = new DoubleAnimationUsingKeyFrames
        {
            Duration=TimeSpan.FromSeconds(17), RepeatBehavior=RepeatBehavior.Forever
        };
        foreach(double at in new[]{2.4,12.1})
        {
            pulse.KeyFrames.Add(new LinearDoubleKeyFrame(0,TimeSpan.FromSeconds(at)));
            pulse.KeyFrames.Add(new LinearDoubleKeyFrame(.58,TimeSpan.FromSeconds(at+.15)));
            pulse.KeyFrames.Add(new LinearDoubleKeyFrame(0,TimeSpan.FromSeconds(at+.86)));
        }
        lightning.BeginAnimation(OpacityProperty,pulse);
    }

    private sealed class DrawingVisualHost(Drawing drawing) : FrameworkElement
    {
        protected override void OnRender(DrawingContext dc) => dc.DrawDrawing(drawing);
    }
}
