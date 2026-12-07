namespace CompactGUI.Core;

public static class CompressionProgressStats
{
    public static TimeSpan? EstimateRemaining(TimeSpan elapsed, long processedBytes, long totalBytes, int progressPercent)
    {
        long seconds = CoreAlgorithms.EstimateRemainingSeconds(elapsed.TotalSeconds, processedBytes, totalBytes, progressPercent);
        return seconds < 0 ? null : TimeSpan.FromSeconds(seconds);
    }

    public static string FormatDuration(TimeSpan duration) =>
        CoreAlgorithms.FormatDurationSeconds((long)Math.Max(0, duration.TotalSeconds));

    public static string FormatRemaining(TimeSpan? remaining)
    {
        return remaining.HasValue ? FormatDuration(remaining.Value) : "--:--";
    }
}
