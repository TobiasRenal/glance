using System;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Threading;
using Velopack;
using Velopack.Sources;

namespace Glance;

internal static class Updates
{
    internal static readonly string Version = typeof(App).Assembly
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;
    private static UpdateManager? manager;
    private static Task? inFlight;
    internal static bool Available => manager != null;
    internal static string Status { get; private set; } = "Pembaruan otomatis tersedia di versi terpasang.";
    internal static event Action? Changed;

    internal static void Start()
    {
        var source = new GithubSource("https://github.com/TobiasRenal/glance", null, Version.Contains('-'));
        var updater = new UpdateManager(source);
        if (!updater.IsInstalled || updater.IsPortable) return;
        manager = updater;
        Status = "Pembaruan diperiksa otomatis setiap hari.";
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
        timer.Tick += async (_,_) => { timer.Interval = TimeSpan.FromDays(1); await Check(); };
        timer.Start();
    }

    internal static Task Check()
    {
        if (manager == null) return Task.CompletedTask;
        if (inFlight == null || inFlight.IsCompleted) inFlight = Download(manager);
        return inFlight;
    }

    private static void Report(string text)
    {
        Status = text;
        Changed?.Invoke();
    }

    private static async Task Download(UpdateManager updater)
    {
        try
        {
            Report("Memeriksa pembaruan…");
            if (updater.UpdatePendingRestart == null)
            {
                var update = await updater.CheckForUpdatesAsync();
                if (update == null) { Report("Glance sudah versi terbaru."); return; }
                Report("Mengunduh pembaruan…");
                await updater.DownloadUpdatesAsync(update);
            }
            Report("Pembaruan siap. Buka ulang Glance untuk memasangnya.");
        }
        catch (Exception e)
        {
            WidgetLog.Error("update",e);
            Report("Belum bisa memeriksa pembaruan. Coba lagi nanti.");
        }
    }
}
