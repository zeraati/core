namespace Common.Extension;

public static class DateTimeExtension
{
    private static readonly TimeZoneInfo IranZone =
        TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time");

    extension(DateTime)
    {
        public static DateTime IranNow =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, IranZone);

        public static DateTime IranToday =>
            DateTime.IranNow.Date;
    }
}