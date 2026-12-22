using System.Globalization;
using System.Resources;

namespace LRentACar.Web.Presentation;

public static class DashboardText
{
    private static readonly ResourceManager Resources = new("LRentACar.Web.Resources.DashboardText", typeof(DashboardText).Assembly);

    public static string Get(string key, params object?[] values)
    {
        var value = Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;
        return values.Length == 0 ? value : string.Format(CultureInfo.CurrentCulture, value, values);
    }

    public static string Month(int month) => CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month);
    public static string ShortMonth(int month) => CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(month);
    public static string Number(int value) => value.ToString("N0", CultureInfo.CurrentCulture);
}
