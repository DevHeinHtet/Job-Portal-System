namespace Shared.Helpers
{
    public static class DatetimeHelper
    {
        public static long ToUnixMilliseconds(DateTime datetime)
        {
            return new DateTimeOffset(datetime).ToUnixTimeSeconds();
        }

        public static DateTime FromUnixMilliseconds(long milliseconds)
        {
            return DateTimeOffset.FromUnixTimeSeconds(milliseconds).DateTime;
        }
    }
}
