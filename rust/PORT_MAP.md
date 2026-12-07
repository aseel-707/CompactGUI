# Port map: CompactGUI

3 of 23 units have a Rust port; no original changed since it was recorded.

## Ports

| Unit | Crate | In Rust | Kept in the original | Cases | Last diff | Original | Last change |
| --- | --- | --- | --- | ---: | ---: | --- | --- |
| `CompactGUI.Matching/CoreAlgorithms.cs` | `rust/corealgorithms-rs` | `CalculateSafeWorkerCount`, `IsDiskImage`, `NormalizeLocalDrivePath`, `IsPathWithinDirectory`, `EstimateRemainingSeconds`, `FormatDurationSeconds` | - | 1075 | 1075/1075 | unchanged | none |
| `CompactGUI.Matching/FileOperationRecovery.cs` | `rust/fileoperationrecovery-rs` | `IsInsufficientDiskSpaceError`, `IsInsufficientDiskSpaceHResult` | - | 24 | 24/24 | unchanged | none |
| `CompactGUI.Matching/SkipListMatcher.cs` | `rust/skiplistmatcher-rs` | `GetExcludedFiles` | - | 220 | 220/220 | unchanged | none |

## Not ported yet

In the order `analyze` suggests.

| Unit | Status | Lines | Exports | Readiness |
| --- | --- | ---: | ---: | ---: |
| `CompactGUI.Core/SharedMethods.cs` | ready | 226 | 12 | 57 |
| `CompactGUI.Core/NTFSInterop.cs` | ready | 29 | 0 | 99 |
| `CompactGUI.Core/FolderChangeMonitor.cs` | ready | 57 | 0 | 90 |
| `CompactGUI.Core/SharedObjects.cs` | ready | 68 | 0 | 88 |
| `CompactGUI.Core/WOFHelper.cs` | caution | 59 | 4 | 88 |
| `CompactGUI.Logging/Core/` | caution | 78 | 24 | 85 |
| `CompactGUI.Logging/Watcher/` | caution | 48 | 19 | 93 |
| `CompactGUI.Logging/SnackbarServiceLog.cs` | caution | 23 | 9 | 95 |
| `CompactGUI.Core/CompressionProgressStats.cs` | caution | 15 | 3 | 95 |
| `CompactGUI.Core/Properties/` | ready | 2 | 0 | 100 |
| `CompactGUI.Logging/HomeViewModelLog.cs` | caution | 17 | 6 | 96 |
| `CompactGUI.Logging/SchedulerServiceLog.cs` | caution | 28 | 8 | 93 |
| `CompactGUI.Logging/SettingsLog.cs` | caution | 30 | 10 | 93 |
| `CompactGUI.Core/ICompressor.cs` | ready | 8 | 0 | 96 |
| `CompactGUI.Core/Settings/` | ready | 99 | 0 | 75 |
| `CompactGUI.Core/ParallelFileRunner.cs` | ready | 162 | 0 | 67 |
| `CompactGUI.Core/Analyser.cs` | ready | 126 | 0 | 68 |
| `CompactGUI.Core/Uncompactor.cs` | ready | 102 | 0 | 65 |
| `CompactGUI.Core/Estimator.cs` | caution | 140 | 0 | 49 |
| `CompactGUI.Core/Compactor.cs` | caution | 160 | 1 | 49 |

Regenerate with `rust-anything map --write`. Commit this file: when the original changes upstream, the next map marks every port whose recording it outdated.
