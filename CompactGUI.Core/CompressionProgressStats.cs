namespace CompactGUI.Core;

public static class CompressionProgressStats
{
    public static TimeSpan? EstimateRemaining(TimeSpan elapsed, long processedBytes, long totalBytes, int progressPercent)
    {
        if (elapsed.TotalSeconds < 0.5)
            return null;

        double fraction = totalBytes > 0
            ? Math.Clamp((double)processedBytes / totalBytes, 0.0, 1.0)
            : Math.Clamp(progressPercent / 100.0, 0.0, 1.0);

        if (fraction <= 0.005)
            return null;

        if (fraction >= 1.0)
            return TimeSpan.Zero;

        double remainingSeconds = elapsed.TotalSeconds * (1.0 - fraction) / fraction;
        if (double.IsNaN(remainingSeconds) || double.IsInfinity(remainingSeconds) || remainingSeconds < 0)
            return null;

        // Cap at 99 hours to avoid overflow on extreme stalls
        remainingSeconds = Math.Min(remainingSeconds, TimeSpan.FromHours(99).TotalSeconds);
        return TimeSpan.FromSeconds(Math.Ceiling(remainingSeconds));
    }

    public static string FormatDuration(TimeSpan duration)
    {
        if (duration < TimeSpan.Zero)
            duration = TimeSpan.Zero;

        return duration.TotalHours >= 1
            ? $"{(int)duration.TotalHours:D2}:{duration.Minutes:D2}:{duration.Seconds:D2}"
            : $"{duration.Minutes:D2}:{duration.Seconds:D2}";
    }

    public static string FormatRemaining(TimeSpan? remaining)
    {
        return remaining.HasValue ? FormatDuration(remaining.Value) : "--:--";
    }
}
