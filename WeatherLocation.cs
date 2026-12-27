using System;
using System.IO;
using System.Globalization;
using System.Threading.Tasks;
using Windows.Devices.Geolocation;

namespace Glance;

public partial class MainWindow
{
    private WeatherCity? detectedCity;
    private DateTime nextDetection;
    private int locationVersion;
    internal bool UseFahrenheit => settings.Fahrenheit;
    internal bool AutoWeather => settings.AutomaticWeather;
    internal string LocationNote { get; private set; } = LocationHelp;
    private const string LocationHelp = "Saat aktif, koordinat perkiraan dikirim ke Open-Meteo. Memilih kota akan mematikan lokasi otomatis.";

    private void ResetDetection()
    {
        locationVersion++;
        nextDetection = default;
        detectedCity = null;
        LocationNote = LocationHelp;
    }

    private void SetAutoWeather(bool enabled)
    {
        ResetDetection();
        settings = settings with { AutomaticWeather = enabled };
        SavePreferences();
        if (enabled) CheckLocation();
        else
        {
            WeatherCache.Clear();
            calendar?.RefreshWeather();
            weatherView?.Refresh();
        }
    }

    internal async void CheckLocation()
    {
        if (!AutoWeather || closed || DateTime.UtcNow < nextDetection) return;
        nextDetection = DateTime.UtcNow.AddMinutes(15);
        int version = ++locationVersion;
        LocationNote = "Mencari lokasi lewat Windows…";
        settingsWindow?.Sync();
        WeatherCity? found = null;
        try
        {
            var locator = new Geolocator { DesiredAccuracy = PositionAccuracy.Default };
            var position = await locator.GetGeopositionAsync(TimeSpan.FromMinutes(10), TimeSpan.FromSeconds(12));
            var p = position.Coordinate.Point.Position;
            double lat = Math.Round(p.Latitude, 2), lon = Math.Round(p.Longitude, 2);
            if (detectedCity is { } prior && prior.Latitude == lat && prior.Longitude == lon)
                found = prior;
            else
            {
                var name = await Task.Run(() => NearestCity(lat,lon));
                found = new WeatherCity(name,lat,lon,null,null);
            }
        }
        catch (Exception e) when (e is UnauthorizedAccessException or TimeoutException or InvalidOperationException
            or System.Runtime.InteropServices.COMException or OperationCanceledException or NotSupportedException or ArgumentException)
        {
            // A disabled sensor or denied desktop permission must not prevent manual forecasts.
        }
        if (closed || version != locationVersion || !AutoWeather) return;
        var previous = City;
        detectedCity = found;
        LocationNote = found != null ? $"Kota terdekat: {found.Name}. {LocationHelp}" :
            "Lokasi tidak tersedia. Cek izin lokasi Windows. " + (ManualCity == null ? "Pilih kota secara manual." : $"Sementara memakai {ManualCity.Name}.");
        settingsWindow?.Sync();
        if (previous == City) return;
        if (previous != null) WeatherCache.Clear();
        calendar?.RefreshWeather();
        weatherView?.Refresh();
    }

    // GeoNames cities15000. Keep the forecast at the device coordinates, even near city borders.
    internal static string NearestCity(double latitude, double longitude)
    {
        using var stream = typeof(MainWindow).Assembly.GetManifestResourceStream("Glance.Cities.tsv");
        if (stream == null) return "Cuaca lokal";
        const double rad = Math.PI / 180;
        double best = Math.Pow(Math.Sin(75d / (2 * 6371)),2); // Avoid distant labels beyond 75 km.
        string name = "Cuaca lokal";
        // Parse coordinates directly in UTF-8. Only allocate a name for a nearer match.
        Span<byte> buffer = stackalloc byte[8192];
        int carry = 0;
        while (true)
        {
            int count = stream.Read(buffer[carry..]);
            var rows = buffer[..(count+carry)];
            while (!rows.IsEmpty)
            {
                int newline = rows.IndexOf((byte)'\n');
                if (newline < 0 && count > 0) break;
                var row = newline < 0 ? rows : rows[..newline];
                rows = newline < 0 ? default : rows[(newline+1)..];
                int split = row.IndexOf((byte)'\t');
                if (split < 0 || !double.TryParse(row[..split],CultureInfo.InvariantCulture,out var lat)
                    || Math.Abs(lat-latitude) > .68) continue;
                row = row[(split+1)..];
                int end = row.IndexOf((byte)'\t');
                if (end < 0 || !double.TryParse(row[..end],CultureInfo.InvariantCulture,out var lon)) continue;
                double distance = Math.Pow(Math.Sin((lat-latitude)*rad/2),2)
                    + Math.Cos(lat*rad)*Math.Cos(latitude*rad)*Math.Pow(Math.Sin((lon-longitude)*rad/2),2);
                if (distance >= best) continue;
                best = distance;
                name = System.Text.Encoding.UTF8.GetString(row[(end+1)..].TrimEnd((byte)'\r'));
            }
            if (count == 0) break;
            rows.CopyTo(buffer);
            carry = rows.Length;
        }
        return name;
    }
}
