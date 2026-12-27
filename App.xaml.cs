using System.Threading;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Glance;

public partial class App : Application
{
    private Mutex? instance;

    protected override void OnExit(ExitEventArgs e)
    {
        instance?.Dispose();
        base.OnExit(e);
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        // Both legacy and current builds use the same settings and must not run together.
        instance = new Mutex(false, @"Local\BatteryWidget.795CA175-003B-4580-AAF2-CEFFEF067D77", out bool first);
        if (!first && !Program.FirstRun)
        {
            Shutdown();
            return;
        }

        // Share a 60 Hz cadence across the clock, weather and UI transitions.
        RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;
        Timeline.DesiredFrameRateProperty.OverrideMetadata(typeof(Timeline), new PropertyMetadata(60));
        base.OnStartup(e);
        if (Program.FirstRun)
        {
            // Closing the welcome dialog must not terminate the dispatcher before the widgets start.
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            var welcome = new WelcomeWindow();
            bool start = welcome.ShowDialog() == true;
            if (!start || !first)
            {
                Shutdown();
                return;
            }
        }
        MainWindow = new MainWindow();
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        MainWindow.Show();
        Updates.Start();
        if (System.Array.IndexOf(e.Args, "--add-clock") >= 0)
            Dispatcher.InvokeAsync(() => ((MainWindow)MainWindow).SetClock(true));
        if (System.Array.IndexOf(e.Args, "--add-calendar") >= 0)
            Dispatcher.InvokeAsync(() => ((MainWindow)MainWindow).SetCalendar(true));
    }
}

