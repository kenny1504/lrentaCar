namespace LRentACar.Core;

public static class BusinessCalendar
{
    private static readonly TimeZoneInfo Managua = TimeZoneInfo.FindSystemTimeZoneById("America/Managua");

    public static int CurrentYear => YearAt(DateTimeOffset.UtcNow);
    public static DateOnly Today => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, Managua).DateTime);

    public static int YearAt(DateTimeOffset instant) => TimeZoneInfo.ConvertTime(instant, Managua).Year;
}
