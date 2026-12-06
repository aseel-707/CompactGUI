using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;

namespace CompactGUI.Core.Settings;

[NotifyPropertyChangedRecipients]
public partial class Settings : ObservableRecipient
{
    // TODO: Add local saving of per-folder skip list

    [ObservableProperty] private decimal settingsVersion = 1.2m; // You may want to inject this value
    [ObservableProperty] private LogLevel logLevel = LogLevel.Information;
    [ObservableProperty] private DateTime resultsDBLastUpdated = DateTime.UnixEpoch;
    [ObservableProperty] private int selectedCompressionMode = 0;
    [ObservableProperty] private bool skipNonCompressable = false;
    [ObservableProperty] private bool skipUserNonCompressable = false;
    [ObservableProperty] private bool watchFolderForChanges = false;
    [ObservableProperty] private List<string> nonCompressableList = new List<string> { ".dl_", ".gif", ".jpg", ".jpeg", ".png", ".wmf", ".mkv", ".mp4", ".wmv", ".avi", ".bik", ".bk2", ".flv", ".ogg", ".mpg", ".m2v", ".m4v", ".vob", ".mp3", ".aac", ".wma", ".flac", ".zip", ".xap", ".rar", ".7z", ".cab", ".lzx", ".docx", ".xlsx", ".pptx", ".vssx", ".vstx", ".onepkg", ".tar", ".gz", ".dmg", ".bz2", ".tgz", ".lz", ".xz", ".txz"};

    [ObservableProperty] private int skipUserFileTypesLevel = 0;
    [ObservableProperty] private bool showNotifications = false;
    [ObservableProperty] private bool startInSystemTray = false;

    [ObservableProperty] private int maxCompressionThreads = 0;
    [ObservableProperty] private bool lockHDDsToOneThread = true;
    [ObservableProperty] private bool estimateCompressionForNonSteamFolders = false;

    [ObservableProperty] private bool enableBackgroundWatcher = true;
    [ObservableProperty] private BackgroundMode backgroundModeSelection = BackgroundMode.IdleOnly;
    [ObservableProperty][NotifyPropertyChangedFor(nameof(NextScheduledBackgroundRun))] private int scheduledBackgroundInterval = 1; // in days
    [ObservableProperty][NotifyPropertyChangedFor(nameof(NextScheduledBackgroundRun))] private int scheduledBackgroundHour = 0; // 0-23
    [ObservableProperty][NotifyPropertyChangedFor(nameof(NextScheduledBackgroundRun))] private int scheduledBackgroundMinute = 0; // 0-59
    [ObservableProperty][NotifyPropertyChangedFor(nameof(NextScheduledBackgroundRun))] private DateTime scheduledBackgroundLastRan = DateTime.MinValue;
    [ObservableProperty] private DateTime nextScheduledBackgroundRun = DateTime.MaxValue;

    [ObservableProperty] private bool allowMultiInstance = false;
    [ObservableProperty] private bool enablePreReleaseUpdates = true;

    [ObservableProperty] private bool isContextIntegrated = true;
    [ObservableProperty] private bool isStartMenuEnabled = true;

    [ObservableProperty] private double windowTop = 0;
    [ObservableProperty] private double windowLeft = 0;
    [ObservableProperty] private double windowWidth = 1300;
    [ObservableProperty] private double windowHeight = 700;
    [ObservableProperty] private WindowState windowState = WindowState.Normal;
    [ObservableProperty] private bool alwaysShowDetailedCompressionMode = false;

    [ObservableProperty] private string language = "en-AU";

    [ObservableProperty] private bool bypassLowSpaceProtection = false;

    [ObservableProperty] private bool disableHardwareRendering = false;

    [ObservableProperty] private bool hideSteamLibraryTab = false;
    [ObservableProperty] private bool hideCompressionDbTab = false;

    partial void OnScheduledBackgroundIntervalChanged(int value) => UpdateNextScheduledBackgroundRun();

    partial void OnScheduledBackgroundHourChanged(int value) => UpdateNextScheduledBackgroundRun();

    partial void OnScheduledBackgroundMinuteChanged(int value) => UpdateNextScheduledBackgroundRun();

    partial void OnScheduledBackgroundLastRanChanged(DateTime value) => UpdateNextScheduledBackgroundRun();

    private void UpdateNextScheduledBackgroundRun()
    {
        DateTime now = DateTime.Now;
        int intervalDays = Math.Max(1, ScheduledBackgroundInterval);
        int hour = Math.Clamp(ScheduledBackgroundHour, 0, 23);
        int minute = Math.Clamp(ScheduledBackgroundMinute, 0, 59);

        DateTime baseDate = ScheduledBackgroundLastRan == DateTime.MinValue
            ? now.Date
            : ScheduledBackgroundLastRan.Date;

        DateTime nextRun = baseDate
            .AddDays(ScheduledBackgroundLastRan == DateTime.MinValue ? 0 : intervalDays)
            .AddHours(hour)
            .AddMinutes(minute);

        if (nextRun <= now)
        {
            double daysBehind = (now - nextRun).TotalDays;
            int steps = (int)Math.Floor(daysBehind / intervalDays) + 1;
            nextRun = nextRun.AddDays(steps * intervalDays);
        }

        NextScheduledBackgroundRun = nextRun;
    }




}

public enum WindowState
{
    Normal,
    Minimized,
    Maximized
}

public enum BackgroundMode
{
    Never,
    IdleOnly,
    Scheduled,
    ScheduledAndIdle
}
