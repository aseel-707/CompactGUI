using System.Text.RegularExpressions;
using CompactGUI.Core;
using Microsoft.Extensions.Logging.Abstractions;

namespace CompactGUI.Tests;

public class ArabicLocalizationAndAnalyserTests
{
    [Fact]
    public void GetPoorlyCompressedExtensions_WhenNotAnalysed_ReturnsEmptyList()
    {
        var analyser = new Analyser(Path.GetTempPath(), NullLogger<Analyser>.Instance);

        var extensions = analyser.GetPoorlyCompressedExtensions();

        Assert.NotNull(extensions);
        Assert.Empty(extensions);
    }

    [Fact]
    public void ArabicLocalization_IsRegisteredAndHasAllBaseKeys()
    {
        string repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        string locDir = Path.Combine(repoRoot, "CompactGUI", "Resources", "Localisation");
        string manifestPath = Path.Combine(locDir, "manifest.toml");
        string enPath = Path.Combine(locDir, "en-AU.toml");
        string arPath = Path.Combine(locDir, "ar-SA.toml");

        Assert.True(File.Exists(manifestPath));
        Assert.True(File.Exists(enPath));
        Assert.True(File.Exists(arPath));

        string manifest = File.ReadAllText(manifestPath);
        Assert.Contains("[locales.\"ar-SA\"]", manifest);
        Assert.Contains("file = \"ar-SA.toml\"", manifest);

        var enKeys = ExtractTomlKeys(File.ReadAllLines(enPath));
        var arKeys = ExtractTomlKeys(File.ReadAllLines(arPath));

        Assert.NotEmpty(enKeys);
        foreach (string key in enKeys)
        {
            Assert.Contains(key, arKeys);
        }
    }

    private static HashSet<string> ExtractTomlKeys(string[] lines)
    {
        var keys = new HashSet<string>(StringComparer.Ordinal);
        string currentContext = string.Empty;
        var keyRegex = new Regex("^\"((?:\\\\.|[^\"])*)\"\\s*=", RegexOptions.Compiled);

        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();
            if (line.StartsWith('#') || string.IsNullOrEmpty(line))
                continue;

            if (line.StartsWith("[context.", StringComparison.Ordinal))
            {
                currentContext = line;
                continue;
            }

            var match = keyRegex.Match(line);
            if (match.Success)
            {
                keys.Add($"{currentContext}|{match.Groups[1].Value}");
            }
        }

        return keys;
    }
}
