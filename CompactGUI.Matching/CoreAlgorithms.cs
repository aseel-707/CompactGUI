namespace CompactGUI.Core;

public static class CoreAlgorithms
{
    public static int CalculateSafeWorkerCount(
        int requestedWorkers,
        long availableFreeSpace,
        long largestAllocatedSize,
        bool containsDiskImage)
    {
        int workerCount = Math.Max(1, requestedWorkers);
        if (containsDiskImage) return 1;
        if (largestAllocatedSize <= 0) return workerCount;

        long usableSpace = availableFreeSpace - largestAllocatedSize;
        if (usableSpace < largestAllocatedSize) return 1;

        long safeWorkers = usableSpace / largestAllocatedSize;
        return (int)Math.Clamp(safeWorkers, 1, workerCount);
    }

    public static bool IsDiskImage(string fileName)
    {
        ReadOnlySpan<char> extension = Path.GetExtension(fileName.AsSpan());
        return extension.Equals(".vhd", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".vhdx", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".vmdk", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".qcow2", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".img", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".iso", StringComparison.OrdinalIgnoreCase);
    }

    public static string NormalizeLocalDrivePath(string folder)
    {
        if (folder.Length < 2 || folder[1] != ':' || !char.IsAsciiLetter(folder[0])) return folder;
        return char.ToUpperInvariant(folder[0]) + folder[1..];
    }

    public static bool IsPathWithinDirectory(string path, string directory)
    {
        string normalizedPath = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        string normalizedDirectory = Path.GetFullPath(directory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        return normalizedPath.Equals(normalizedDirectory, StringComparison.OrdinalIgnoreCase)
            || normalizedPath.StartsWith(normalizedDirectory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
    }

    public static long EstimateRemainingSeconds(double elapsedSeconds, long processedBytes, long totalBytes, int progressPercent)
    {
        if (double.IsNaN(elapsedSeconds) || double.IsInfinity(elapsedSeconds) || elapsedSeconds < 0.5)
            return -1;

        double fraction = totalBytes > 0
            ? Math.Clamp((double)processedBytes / totalBytes, 0.0, 1.0)
            : Math.Clamp(progressPercent / 100.0, 0.0, 1.0);

        if (fraction <= 0.005)
            return -1;

        if (fraction >= 1.0)
            return 0;

        double remainingSeconds = elapsedSeconds * (1.0 - fraction) / fraction;
        if (double.IsNaN(remainingSeconds) || double.IsInfinity(remainingSeconds) || remainingSeconds < 0)
            return -1;

        const double maxSeconds = 99.0 * 3600.0;
        return (long)Math.Ceiling(Math.Min(remainingSeconds, maxSeconds));
    }

    public static string FormatDurationSeconds(long totalSeconds)
    {
        if (totalSeconds < 0)
            totalSeconds = 0;

        long hours = totalSeconds / 3600;
        long minutes = (totalSeconds % 3600) / 60;
        long seconds = totalSeconds % 60;

        return hours >= 1
            ? $"{hours:D2}:{minutes:D2}:{seconds:D2}"
            : $"{minutes:D2}:{seconds:D2}";
    }
}
