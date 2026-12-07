//! The Rust port of `CompactGUI.Matching/FileOperationRecovery.cs`.

#![forbid(unsafe_code)]

const ERROR_HANDLE_DISK_FULL: i32 = 39;
const ERROR_DISK_FULL: i32 = 112;
const ERROR_DISK_QUOTA_EXCEEDED: i32 = 1295;

/// Port of `IsInsufficientDiskSpaceError` (`CompactGUI.Matching/FileOperationRecovery.cs:16`).
pub fn is_insufficient_disk_space_error(error_code: i64) -> Result<bool, String> {
    let code = error_code as i32;
    Ok(matches!(
        code,
        ERROR_HANDLE_DISK_FULL | ERROR_DISK_FULL | ERROR_DISK_QUOTA_EXCEEDED
    ))
}

/// Port of `IsInsufficientDiskSpaceHResult` (`CompactGUI.Matching/FileOperationRecovery.cs:19`).
pub fn is_insufficient_disk_space_h_result(h_result: i64) -> Result<bool, String> {
    let hr = h_result as i32;
    let code = hr & 0xFFFF;
    let facility_matches = (hr & (0xFFFF_0000_u32 as i32)) == (0x8007_0000_u32 as i32);
    Ok(facility_matches && is_insufficient_disk_space_error(i64::from(code))?)
}
