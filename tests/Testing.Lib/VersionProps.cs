using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator.Testing.Lib;

/// <summary>
/// Reads the public-package version from its single source of truth
/// (Version.props at the repo root).
/// </summary>
public static class VersionProps {
    public static string ReadVersion(string repoRoot) {
        var path = Path.Combine(repoRoot, "Version.props");
        var version = XDocument.Load(path).Descendants().FirstOrDefault(e => e.Name.LocalName == "Version")?.Value;
        if (string.IsNullOrWhiteSpace(version)) {
            throw new FileNotFoundException($"Version not found in {path}");
        }
        return version;
    }

    /// <summary>
    /// Reads the version that appears in .nupkg filenames and nuspecs,
    /// i.e. the NuGet-normalized form of the MSBuild Version.
    /// </summary>
    public static string ReadPackageVersion(string repoRoot) {
        return NormalizePackageVersion(ReadVersion(repoRoot));
    }

    /// <summary>
    /// Normalizes an MSBuild <c>Version</c> to the form NuGet uses for package
    /// identity (.nupkg filename): a 4th component of zero is dropped
    /// (0.5.0.0 → 0.5.0); a nonzero 4th component is kept (0.4.0.7).
    /// </summary>
    public static string NormalizePackageVersion(string version) {
        var components = version.Split('.');
        if (components.Length == 4 && components[3] == "0") {
            return string.Join('.', components[0], components[1], components[2]);
        }
        return version;
    }
}
