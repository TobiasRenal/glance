using System;
using Velopack;

namespace Glance;

internal static class Program
{
    internal static bool FirstRun { get; private set; }

    [STAThread]
    public static void Main()
    {
        VelopackApp.Build()
            .OnFirstRun(_ => FirstRun = true)
            .OnBeforeUninstallFastCallback(_ =>
            {
                try { LoginStartup.Set(false); }
                catch (Exception e) { WidgetLog.Error("remove startup", e); }
            })
            .SetAutoApplyOnStartup(true)
            .Run();
        App.Main();
    }
}
