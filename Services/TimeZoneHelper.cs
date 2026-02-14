namespace StudentManagementSystem.Services;

public static class TimeZoneHelper
{
    private static readonly TimeZoneInfo PhnomPenhTimeZone;

    static TimeZoneHelper()
    {
        try
        {
            // Try IANA timezone ID (for Linux/Mac)
            PhnomPenhTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Bangkok");
        }
        catch (TimeZoneNotFoundException)
        {
            // Fallback to Windows timezone ID
            PhnomPenhTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
        }
    }

    /// <summary>
    /// Gets the current time in Phnom Penh timezone (UTC+7)
    /// </summary>
    public static DateTime GetPhnomPenhTime()
    {
        return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, PhnomPenhTimeZone);
    }

    /// <summary>
    /// Converts UTC time to Phnom Penh time
    /// </summary>
    public static DateTime ConvertToPhnomPenhTime(DateTime utcDateTime)
    {
        if (utcDateTime.Kind != DateTimeKind.Utc)
        {
            utcDateTime = DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);
        }
        return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, PhnomPenhTimeZone);
    }

    /// <summary>
    /// Converts Phnom Penh time to UTC
    /// </summary>
    public static DateTime ConvertToUtc(DateTime phnomPenhDateTime)
    {
        return TimeZoneInfo.ConvertTimeToUtc(phnomPenhDateTime, PhnomPenhTimeZone);
    }

    /// <summary>
    /// Gets the timezone info for Phnom Penh
    /// </summary>
    public static TimeZoneInfo GetTimeZone()
    {
        return PhnomPenhTimeZone;
    }

    /// <summary>
    /// Formats a date time with Phnom Penh timezone indicator
    /// </summary>
    public static string FormatWithTimeZone(DateTime dateTime, string format = "yyyy-MM-dd HH:mm:ss")
    {
        var phnomPenhTime = dateTime.Kind == DateTimeKind.Utc 
            ? ConvertToPhnomPenhTime(dateTime) 
            : dateTime;
        return $"{phnomPenhTime.ToString(format)} (GMT+7)";
    }
}
