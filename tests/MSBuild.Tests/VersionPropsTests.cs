using PxtlCa.XmlCommentMarkDownGenerator.Testing.Lib;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.MSBuild.Tests;

/// <summary>
/// NuGet version normalization for .nupkg filenames: a 4th component of zero is
/// dropped (0.5.0.0 → 0.5.0); a nonzero 4th component is kept (0.4.0.7).
/// </summary>
public class VersionPropsTests {
    [Theory]
    [InlineData("0.5.0.0", "0.5.0")]
    [InlineData("1.0.0.0", "1.0.0")]
    [InlineData("0.4.0.7", "0.4.0.7")]
    [InlineData("0.5.0", "0.5.0")]
    [InlineData("1.2.3", "1.2.3")]
    public void NormalizePackageVersion_MatchesNupkgFilenameVersion(string msbuildVersion, string expected) {
        Assert.Equal(expected, VersionProps.NormalizePackageVersion(msbuildVersion));
    }
}
