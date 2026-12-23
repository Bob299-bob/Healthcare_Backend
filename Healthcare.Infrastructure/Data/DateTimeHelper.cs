
namespace Healthcare.Infrastructure.Data;

public static class DateTimeHelper
{
    public static DateTime ToUtc(DateTime dateTime)
    {
        return dateTime.Kind switch
        {
            DateTimeKind.Utc => dateTime,

            DateTimeKind.Local => dateTime.ToUniversalTime(),

            DateTimeKind.Unspecified =>
                DateTime.SpecifyKind(dateTime, DateTimeKind.Local)
                    .ToUniversalTime(),

            _ => dateTime
        };
    }
}
