using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerToolType]
public static class TimeTools
{

    [McpServerTool, Description("Gets the current time")]
    public static string GetCurrentTime()
    {
        return DateTimeOffset.Now.ToString();
    }

    [McpServerTool, Description("Gets time in specific timezone")]
    public static string GetTimeInTimezone([Description("Timezone ID (e.g., 'Eastern Standard Time', 'UTC')")] string timezone)
    {
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(timezone);
            var convertedTime = TimeZoneInfo.ConvertTime(DateTimeOffset.Now, tz);
            return $"{convertedTime:yyyy-MM-dd HH:mm:ss} ({tz.DisplayName})";
        }
        catch (TimeZoneNotFoundException)
        {
            return $"Error: Timezone '{timezone}' not found. Use 'GetAvailableTimezones' to see valid options.";
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }
    }

    [McpServerTool, Description("Gets list of available timezones")]
    public static string[] GetAvailableTimezones()
    {
        return TimeZoneInfo.GetSystemTimeZones()
            .Take(50)
            .Select(tz => $"{tz.Id} - {tz.DisplayName}")
            .ToArray();
    }

    [McpServerTool, Description("Converts time between timezones")]
    public static string ConvertTimeBetweenTimezones(
        [Description("Source timezone ID")] string sourceTimezone,
        [Description("Target timezone ID")] string targetTimezone,
        [Description("Time to convert (yyyy-MM-dd HH:mm:ss, optional, defaults to now)")] string? timeToConvert = null)
    {
        try
        {
            var sourceTz = TimeZoneInfo.FindSystemTimeZoneById(sourceTimezone);
            var targetTz = TimeZoneInfo.FindSystemTimeZoneById(targetTimezone);
            
            var sourceTime = string.IsNullOrEmpty(timeToConvert) 
                ? DateTimeOffset.Now 
                : DateTimeOffset.ParseExact(timeToConvert, "yyyy-MM-dd HH:mm:ss", null);
            
            var sourceTimeWithZone = TimeZoneInfo.ConvertTime(sourceTime, sourceTz);
            var targetTime = TimeZoneInfo.ConvertTime(sourceTimeWithZone, targetTz);
            
            return $"{sourceTime:yyyy-MM-dd HH:mm:ss} ({sourceTz.DisplayName}) -> {targetTime:yyyy-MM-dd HH:mm:ss} ({targetTz.DisplayName})";
        }
        catch (FormatException)
        {
            return "Error: Invalid time format. Use yyyy-MM-dd HH:mm:ss";
        }
        catch (TimeZoneNotFoundException ex)
        {
            return $"Error: {ex.Message}";
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }
    }

    [McpServerTool, Description("Gets Unix timestamp")]
    public static long GetUnixTimestamp()
    {
        return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    [McpServerTool, Description("Converts Unix timestamp to readable time")]
    public static string ConvertUnixTimestamp([Description("Unix timestamp")] long timestamp)
    {
        try
        {
            var dateTime = DateTimeOffset.FromUnixTimeSeconds(timestamp);
            return dateTime.ToString("yyyy-MM-dd HH:mm:ss UTC");
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }
    }

    [McpServerTool, Description("Gets current time in multiple formats")]
    public static string GetTimeInFormats()
    {
        var now = DateTimeOffset.Now;
        return $"ISO 8601: {now:O}\n" +
               $"Local: {now:yyyy-MM-dd HH:mm:ss}\n" +
               $"UTC: {now:yyyy-MM-dd HH:mm:ss} UTC\n" +
               $"Unix: {now.ToUnixTimeSeconds()}\n" +
               $"RFC 1123: {now:R}";
    }
}