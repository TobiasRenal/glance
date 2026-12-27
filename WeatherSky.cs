using System;
using System.Windows.Media;

namespace Glance;

internal sealed partial class WeatherWindow
{
    private readonly record struct Sky(uint Top, uint Horizon, uint Bottom, bool Light = false);

    private enum Daylight { Night, Dawn, Morning, Day, Evening, Dusk }
    private Daylight period;
    private bool NightIcon => period is Daylight.Night or Daylight.Dawn or Daylight.Dusk;
    private DateTime localTime;

    private static DateTime CityTime(Weather.Snapshot snapshot)
    {
        var utc = DateTime.UtcNow;
        if (snapshot.Timezone is string id && TimeZoneInfo.TryFindSystemTimeZoneById(id,out var zone))
            return TimeZoneInfo.ConvertTimeFromUtc(utc,zone);
        return utc.AddSeconds(snapshot.Utc_offset_seconds);
    }

    private static Daylight PeriodAt(Weather.Snapshot snapshot, DateTime local)
    {
        int i = Array.FindIndex(snapshot.Daily.Time, t => t.Date == local.Date);
        if (i < 0 || snapshot.Daily.Sunrise[i] is not DateTime rise ||
            snapshot.Daily.Sunset[i] is not DateTime set || rise >= set)
            return snapshot.Current.Is_day == 1 ? Daylight.Day : Daylight.Night;
        if (local < rise.AddMinutes(-35) || local >= set.AddMinutes(35)) return Daylight.Night;
        if (local < rise) return Daylight.Dawn;
        if (local >= set) return Daylight.Dusk;
        double span = (set-rise).TotalHours;
        if (local < rise.AddHours(Math.Min(3.5,span/3))) return Daylight.Morning;
        if (local >= set.AddHours(-Math.Min(2,span/3))) return Daylight.Evening;
        return Daylight.Day;
    }

    private void UpdateSkyTime()
    {
        if (data == null || !IsVisible || paused) return;
        var now = CityTime(data);
        if (PeriodAt(data,now) != period || layout == WeatherLayout.Sun || now.Date != localTime.Date)
            Draw();
    }

    private static Sky SkyFor(int? code, Daylight phase)
    {
        if (phase is Daylight.Dawn or Daylight.Dusk)
            return code switch
            {
                >= 95 => new(0x28283F,0x56506A,0x70627E),
                >= 51 => new(0x394B63,0x596B85,0x806F7B),
                >= 3 => new(0x394B68,0x69718A,0x937474),
                _ when phase == Daylight.Dawn => new(0x354E89,0x85668E,0xAC776F),
                _ => new(0x352F69,0x784F82,0xA25460)
            };
        if (phase == Daylight.Morning)
            return code switch
            {
                >= 95 => new(0x424966,0x645F7E,0x826B80),
                >= 51 => new(0x91A5BC,0xC4CAD4,0xE8D2C6,true),
                >= 3 => new(0x9EBBD8,0xD2D6E1,0xF9DEC5,true),
                _ => new(0x83B8EE,0xFFD0B7,0xFFE7B0,true)
            };
        if (phase == Daylight.Evening)
            return code switch
            {
                >= 95 => new(0x33354F,0x57526C,0x896173),
                >= 51 => new(0x485672,0x6C6A81,0x926F75),
                >= 3 => new(0x999EC7,0xE2B5AE,0xF6CA9C,true),
                _ => new(0x9995DC,0xFFAD8B,0xFFD28E,true)
            };
        if (phase == Daylight.Night)
            return code switch
            {
                >= 95 => new(0x100F22, 0x2E2948, 0x48415E),
                71 or 73 or 75 or 77 or 85 or 86 => new(0x283D5B, 0x435D7B, 0x657C95),
                >= 51 => new(0x101C2C, 0x26394D, 0x394F62),
                45 or 48 => new(0x344252, 0x536171, 0x677684),
                3 => new(0x1D2B43, 0x344660, 0x52657B),
                2 => new(0x162748, 0x314976, 0x4A648B),
                _ => new(0x09143B, 0x1A326C, 0x315389)
            };

        return code switch
        {
            >= 95 => new(0x35425B, 0x55637A, 0x798499),
            71 or 73 or 75 or 77 or 85 or 86 => new(0xA2BCD4, 0xD0DFED, 0xE9F1F7, true),
            65 or 67 or 82 => new(0x8397AA, 0xA8B8C5, 0xC7D1D8, true),
            >= 51 => new(0x9BAEBD, 0xBAC8D1, 0xD6DFE3, true),
            45 or 48 => new(0xB2BEC6, 0xD2D8DB, 0xDFE4E6, true),
            3 => new(0x91ADC7, 0xB3CADB, 0xCDDCE7, true),
            2 => new(0x75B8E9, 0xA6D5F3, 0xD5E8F3, true),
            _ => new(0x56B4F4, 0x83CEFF, 0xB8E9FF, true)
        };
    }

    private static Color SkyColor(uint rgb) =>
        Color.FromArgb(248, (byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);

    private void ApplySky(DateTime? previewTime)
    {
        if (data != null)
        {
            localTime = previewTime ?? CityTime(data);
            period = PeriodAt(data,localTime);
        }
        var sky = data == null ? new Sky(0x124C89,0x326BA4,0x478BCC)
            : SkyFor(data.Current.Weather_code,period);
        Foreground = sky.Light ? new SolidColorBrush(Color.FromRgb(12,36,58)) : Brushes.White;
        card.Background = new LinearGradientBrush(new GradientStopCollection
        {
            new(SkyColor(sky.Top),0), new(SkyColor(sky.Horizon),.68), new(SkyColor(sky.Bottom),1)
        },90);
    }
}