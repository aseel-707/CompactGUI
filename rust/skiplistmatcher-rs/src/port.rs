//! The Rust port of `CompactGUI.Core/SkipListMatcher.cs`.

#![forbid(unsafe_code)]

use std::collections::HashSet;
use std::path::Path;

use globset::{GlobBuilder, GlobSetBuilder};

/// Port of `GetExcludedFiles` (`CompactGUI.Core/SkipListMatcher.cs:7`).
pub fn get_excluded_files(
    root_directory: String,
    all_files: Vec<String>,
    patterns: Vec<String>,
) -> Result<Vec<String>, String> {
    if patterns.is_empty() {
        return Ok(Vec::new());
    }

    let mut set_builder = GlobSetBuilder::new();
    let mut has_glob = false;
    for glob in normalise_patterns(&patterns, &root_directory) {
        if let Ok(built) = GlobBuilder::new(&glob)
            .case_insensitive(true)
            .literal_separator(true)
            .build()
        {
            set_builder.add(built);
            has_glob = true;
        }
    }
    let glob_set = set_builder
        .build()
        .map_err(|e| format!("System.ArgumentException: {e}"))?;

    let mut seen = HashSet::new();
    let mut excluded = Vec::new();

    for file in &all_files {
        let rel = get_relative_path(&root_directory, file)?.replace('\\', "/");
        if !has_glob {
            continue;
        }
        if let Some(matched) = match_relative(&rel, &glob_set) {
            let full = get_full_path(&path_combine(&root_directory, &matched))?;
            if seen.insert(upper(&full)) {
                excluded.push(full);
            }
        }
    }

    Ok(excluded)
}

fn normalise_patterns(entries: &[String], root: &str) -> Vec<String> {
    let mut out = Vec::new();
    for entry in entries {
        let trimmed = entry.trim().trim_matches(['\\', '/']);
        if trimmed.is_empty() {
            continue;
        }
        let mut pat = trimmed.to_string();
        if is_rooted(&pat)
            && let Ok(rel) = get_relative_path(root, &pat)
        {
            let fwd = rel.replace('\\', "/");
            if !fwd.starts_with("../") && fwd != ".." {
                pat = fwd;
            }
        }
        let has_wild = pat.contains(['*', '?']);
        let has_sep = pat.contains(['\\', '/']);
        if !has_sep && (pat.starts_with('.') || pat.starts_with("*.")) {
            let ext = pat.strip_prefix('*').unwrap_or(&pat);
            out.push(format!("**/*{ext}"));
        } else if !has_wild && !has_sep {
            out.push(format!("**/{pat}"));
        } else {
            out.push(pat.replace('\\', "/"));
        }
    }
    out
}

fn match_relative(rel: &str, glob_set: &globset::GlobSet) -> Option<String> {
    let effective = if is_rooted(rel) {
        let cwd = std::env::current_dir()
            .ok()?
            .to_string_lossy()
            .replace('\\', "/");
        let prefix = if cwd.ends_with('/') {
            cwd
        } else {
            format!("{cwd}/")
        };
        let norm = rel.replace('\\', "/");
        if !upper(&norm).starts_with(&upper(&prefix)) {
            return None;
        }
        norm.chars().skip(prefix.chars().count()).collect()
    } else {
        rel.to_string()
    };

    let segs: Vec<&str> = effective
        .split('/')
        .filter(|s| !s.is_empty() && *s != ".")
        .collect();
    if segs.is_empty() || segs.contains(&"..") {
        return None;
    }
    let clean = segs.join("/");
    glob_set.is_match(&clean).then_some(clean)
}

fn is_rooted(p: &str) -> bool {
    let b = p.as_bytes();
    matches!(b.first(), Some(b'\\' | b'/'))
        || (b.len() >= 2 && b[0].is_ascii_alphabetic() && b[1] == b':')
}

fn path_combine(p1: &str, p2: &str) -> String {
    if p1.is_empty() || is_rooted(p2) {
        p2.to_string()
    } else if p2.is_empty() {
        p1.to_string()
    } else if matches!(p1.as_bytes().last(), Some(b'\\' | b'/')) {
        format!("{p1}{p2}")
    } else {
        format!("{p1}\\{p2}")
    }
}

fn get_full_path(p: &str) -> Result<String, String> {
    if p.is_empty() {
        return Err("System.ArgumentException: The path is empty. (Parameter 'path')".into());
    }
    std::path::absolute(Path::new(p))
        .map(|a| a.to_string_lossy().into_owned())
        .map_err(|e| format!("System.ArgumentException: {e}"))
}

fn split_root(full: &str) -> (String, Vec<String>) {
    let norm = full.replace('/', "\\");
    let b = norm.as_bytes();
    if b.len() >= 3 && b[0].is_ascii_alphabetic() && b[1] == b':' && b[2] == b'\\' {
        return (
            norm[..3].into(),
            norm[3..]
                .split('\\')
                .filter(|s| !s.is_empty())
                .map(Into::into)
                .collect(),
        );
    }
    if let Some(rest) = norm.strip_prefix("\\\\") {
        let parts: Vec<&str> = rest.split('\\').filter(|s| !s.is_empty()).collect();
        if parts.len() >= 2 {
            return (
                format!("\\\\{}\\{}\\", parts[0], parts[1]),
                parts[2..].iter().map(|s| (*s).into()).collect(),
            );
        }
    }
    (
        String::new(),
        norm.split('\\')
            .filter(|s| !s.is_empty())
            .map(Into::into)
            .collect(),
    )
}

fn get_relative_path(from: &str, to: &str) -> Result<String, String> {
    if from.is_empty() {
        return Err("System.ArgumentException: The path is empty. (Parameter 'relativeTo')".into());
    }
    if to.is_empty() {
        return Err("System.ArgumentException: The path is empty. (Parameter 'path')".into());
    }
    let (fr, fs) = split_root(&get_full_path(from)?);
    let full_to = get_full_path(to)?;
    let (tr, ts) = split_root(&full_to);
    if upper(&fr) != upper(&tr) {
        return Ok(full_to);
    }
    let common = fs
        .iter()
        .zip(&ts)
        .take_while(|(a, b)| upper(a) == upper(b))
        .count();
    if common == fs.len() && common == ts.len() {
        return Ok(".".into());
    }
    let mut parts: Vec<&str> = vec![".."; fs.len() - common];
    parts.extend(ts[common..].iter().map(String::as_str));
    Ok(parts.join("\\"))
}

fn upper(s: &str) -> String {
    s.chars().flat_map(char::to_uppercase).collect()
}
