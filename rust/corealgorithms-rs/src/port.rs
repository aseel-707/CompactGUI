//! The Rust port of `CompactGUI.Matching/CoreAlgorithms.cs`.

#![forbid(unsafe_code)]

use std::path::Path;

/// Port of `CalculateSafeWorkerCount` (`CompactGUI.Matching/CoreAlgorithms.cs:5`).
pub fn calculate_safe_worker_count(
    requested_workers: i64,
    available_free_space: i64,
    largest_allocated_size: i64,
    contains_disk_image: bool,
) -> Result<i64, String> {
    let worker_count = (requested_workers as i32).max(1) as i64;
    if contains_disk_image || largest_allocated_size <= 0 {
        return Ok(if contains_disk_image { 1 } else { worker_count });
    }

    let usable_space = available_free_space.wrapping_sub(largest_allocated_size);
    if usable_space < largest_allocated_size {
        return Ok(1);
    }

    let safe_workers = usable_space / largest_allocated_size;
    Ok(safe_workers.clamp(1, worker_count))
}

/// Port of `IsDiskImage` (`CompactGUI.Matching/CoreAlgorithms.cs:22`).
pub fn is_disk_image(file_name: String) -> Result<bool, String> {
    let ext = dotnet_get_extension(&file_name);
    Ok(matches!(
        ext.to_ascii_lowercase().as_str(),
        ".vhd" | ".vhdx" | ".vmdk" | ".qcow2" | ".img" | ".iso"
    ))
}

fn dotnet_get_extension(path: &str) -> &str {
    let bytes = path.as_bytes();
    let mut i = bytes.len();
    while i > 0 {
        i -= 1;
        match bytes[i] {
            b'.' => {
                return if i != bytes.len() - 1 { &path[i..] } else { "" };
            }
            b'\\' | b'/' | b':' => break,
            _ => {}
        }
    }
    ""
}

/// Port of `NormalizeLocalDrivePath` (`CompactGUI.Matching/CoreAlgorithms.cs:33`).
pub fn normalize_local_drive_path(folder: String) -> Result<String, String> {
    let bytes = folder.as_bytes();
    if bytes.len() < 2 || bytes[1] != b':' || !bytes[0].is_ascii_alphabetic() {
        return Ok(folder);
    }
    let mut out = String::with_capacity(folder.len());
    out.push((bytes[0] as char).to_ascii_uppercase());
    out.push_str(&folder[1..]);
    Ok(out)
}

/// Port of `IsPathWithinDirectory` (`CompactGUI.Matching/CoreAlgorithms.cs:39`).
pub fn is_path_within_directory(path: String, directory: String) -> Result<bool, String> {
    let norm_path = full_path_trimmed(&path)?;
    let norm_dir = full_path_trimmed(&directory)?;

    let p_up = upper(&norm_path);
    let d_up = upper(&norm_dir);
    Ok(p_up == d_up || p_up.starts_with(&format!("{d_up}\\")))
}

fn full_path_trimmed(p: &str) -> Result<String, String> {
    if p.is_empty() {
        return Err("System.ArgumentException: The path is empty. (Parameter 'path')".into());
    }
    let abs =
        std::path::absolute(Path::new(p)).map_err(|e| format!("System.ArgumentException: {e}"))?;
    Ok(abs
        .to_string_lossy()
        .trim_end_matches(['\\', '/'])
        .to_string())
}

fn upper(s: &str) -> String {
    s.chars().flat_map(char::to_uppercase).collect()
}

/// Port of `EstimateRemainingSeconds` (`CompactGUI.Matching/CoreAlgorithms.cs:48`).
pub fn estimate_remaining_seconds(
    elapsed_seconds: f64,
    processed_bytes: i64,
    total_bytes: i64,
    progress_percent: i64,
) -> Result<i64, String> {
    if elapsed_seconds.is_nan() || elapsed_seconds.is_infinite() || elapsed_seconds < 0.5 {
        return Ok(-1);
    }

    let fraction = if total_bytes > 0 {
        (processed_bytes as f64 / total_bytes as f64).clamp(0.0, 1.0)
    } else {
        ((progress_percent as i32) as f64 / 100.0).clamp(0.0, 1.0)
    };

    if fraction <= 0.005 {
        return Ok(-1);
    }
    if fraction >= 1.0 {
        return Ok(0);
    }

    let remaining = elapsed_seconds * (1.0 - fraction) / fraction;
    if remaining.is_nan() || remaining.is_infinite() || remaining < 0.0 {
        return Ok(-1);
    }

    const MAX_SECONDS: f64 = 99.0 * 3600.0;
    Ok(remaining.min(MAX_SECONDS).ceil() as i64)
}

/// Port of `FormatDurationSeconds` (`CompactGUI.Matching/CoreAlgorithms.cs:71`).
pub fn format_duration_seconds(total_seconds: i64) -> Result<String, String> {
    let secs = total_seconds.max(0);
    let hours = secs / 3600;
    let minutes = (secs % 3600) / 60;
    let seconds = secs % 60;

    if hours >= 1 {
        Ok(format!("{hours:02}:{minutes:02}:{seconds:02}"))
    } else {
        Ok(format!("{minutes:02}:{seconds:02}"))
    }
}
