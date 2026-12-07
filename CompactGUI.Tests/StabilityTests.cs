using CompactGUI.Core;
using CompactGUI.Core.Settings;

namespace CompactGUI.Tests;

public class StabilityTests
{
    [Theory]
    [InlineData(-10)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(7)]
    public void Settings_ScheduledBackgroundInterval_NeverHangsAndSchedulesFutureRun(int intervalDays)
    {
        var settings = new Settings();
        DateTime before = DateTime.Now;

        settings.ScheduledBackgroundInterval = intervalDays;
        settings.ScheduledBackgroundHour = 3;
        settings.ScheduledBackgroundMinute = 30;

        Assert.True(settings.NextScheduledBackgroundRun > before);
        Assert.Equal(3, settings.NextScheduledBackgroundRun.Hour);
        Assert.Equal(30, settings.NextScheduledBackgroundRun.Minute);
    }

    [Fact]
    public void Settings_OutOfRangeHourAndMinute_AreClampedSafely()
    {
        var settings = new Settings();

        settings.ScheduledBackgroundHour = 99;
        settings.ScheduledBackgroundMinute = -15;

        Assert.Equal(23, settings.NextScheduledBackgroundRun.Hour);
        Assert.Equal(0, settings.NextScheduledBackgroundRun.Minute);
        Assert.True(settings.NextScheduledBackgroundRun > DateTime.Now);
    }

    [Fact]
    public void Settings_VeryOldLastRanDate_ComputesNextRunQuickly()
    {
        var settings = new Settings();
        var sw = System.Diagnostics.Stopwatch.StartNew();

        settings.ScheduledBackgroundInterval = 3;
        settings.ScheduledBackgroundLastRan = new DateTime(1990, 1, 1);

        sw.Stop();

        Assert.True(sw.ElapsedMilliseconds < 500, $"Expected fast O(1) schedule computation, took {sw.ElapsedMilliseconds}ms");
        Assert.True(settings.NextScheduledBackgroundRun > DateTime.Now);
    }

    [Fact]
    public void CompressionProgressStats_ComputesAndFormatsEtaAccurately()
    {
        var eta = CompressionProgressStats.EstimateRemaining(TimeSpan.FromSeconds(10), 250, 1000, 25);
        Assert.NotNull(eta);
        Assert.Equal("00:30", CompressionProgressStats.FormatRemaining(eta));
        Assert.Equal("--:--", CompressionProgressStats.FormatRemaining(null));
        Assert.Equal("01:05:09", CompressionProgressStats.FormatDuration(new TimeSpan(1, 5, 9)));
    }

    [Theory]
    [InlineData(16, 90_000_000_000L, 10_000_000_000L, false, 8)]
    [InlineData(16, 500_000_000_000L, 10_000_000_000L, false, 16)]
    [InlineData(16, 15_000_000_000L, 10_000_000_000L, false, 1)]
    [InlineData(16, 500_000_000_000L, 10_000_000_000L, true, 1)]
    public void Compactor_CalculateSafeWorkerCount_ScalesSafelyWithFreeSpace(
        int requested, long freeSpace, long largestFile, bool containsDiskImage, int expected)
    {
        Assert.Equal(expected, Compactor.CalculateSafeWorkerCount(requested, freeSpace, largestFile, containsDiskImage));
    }

    [Fact]
    public async Task Analyser_SinglePass_DetectsDirectStorageAndComputesSizes()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "CompactGUI_AnalyserTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            await File.WriteAllBytesAsync(Path.Combine(tempDir, "data.bin"), new byte[4096]);
            await File.WriteAllBytesAsync(Path.Combine(tempDir, "dstorage.dll"), new byte[1024]);

            using var analyser = new Analyser(tempDir, Microsoft.Extensions.Logging.Abstractions.NullLogger<Analyser>.Instance);
            var files = await analyser.GetAnalysedFilesAsync(CancellationToken.None);

            Assert.NotNull(files);
            Assert.Equal(2, files.Count);
            Assert.True(analyser.IsDirectStorage);
            Assert.Equal(5120, analyser.UncompressedBytes);
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }
}
