using System;
using Velopack;

namespace Glance;

internal static class Program
{
    [STAThread]
    public static void Main()
    {
        VelopackApp.Build()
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
