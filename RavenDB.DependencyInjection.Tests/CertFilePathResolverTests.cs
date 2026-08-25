using Raven.DependencyInjection;
using Xunit;

namespace RavenDB.DependencyInjection.Tests;

public class CertFilePathResolverTests
{
    private static readonly string Home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
    private static readonly string ContentRoot = Path.Combine(Path.GetTempPath(), "raven-app");

    [Fact]
    public void HomeTildeSlash_ResolvesUnderUserProfile()
    {
        var resolved = CertFilePathResolver.Resolve("~/.keys/cluster.pfx", ContentRoot);

        Assert.Equal(Path.GetFullPath(Path.Combine(Home, ".keys", "cluster.pfx")), resolved);
    }

    [Fact]
    public void HomeTildeBackslash_ResolvesUnderUserProfile()
    {
        var resolved = CertFilePathResolver.Resolve("~\\.keys\\cluster.pfx", ContentRoot);

        Assert.Equal(Path.GetFullPath(Path.Combine(Home, ".keys", "cluster.pfx")), resolved);
    }

    [Fact]
    public void HomeTildeAlone_ResolvesToUserProfile()
    {
        var resolved = CertFilePathResolver.Resolve("~", ContentRoot);

        Assert.Equal(Path.GetFullPath(Home), resolved);
    }

    [Fact]
    public void RelativePath_ResolvesAgainstContentRoot()
    {
        var resolved = CertFilePathResolver.Resolve("certs/cluster.pfx", ContentRoot);

        Assert.Equal(Path.GetFullPath(Path.Combine(ContentRoot, "certs", "cluster.pfx")), resolved);
    }

    [Fact]
    public void TildeWithoutSeparator_IsRelativeToContentRoot()
    {
        var resolved = CertFilePathResolver.Resolve("~backup.pfx", ContentRoot);

        Assert.Equal(Path.GetFullPath(Path.Combine(ContentRoot, "~backup.pfx")), resolved);
    }

    [Fact]
    public void WhitespaceIsTrimmed()
    {
        var resolved = CertFilePathResolver.Resolve("  ~/.keys/cluster.pfx  ", ContentRoot);

        Assert.Equal(Path.GetFullPath(Path.Combine(Home, ".keys", "cluster.pfx")), resolved);
    }

    [Fact]
    public void Empty_Throws()
    {
        Assert.Throws<ArgumentException>(() => CertFilePathResolver.Resolve("  ", ContentRoot));
    }

    [Fact]
    public void FullyQualifiedUnixPath_IsUnchangedOnUnix()
    {
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        var resolved = CertFilePathResolver.Resolve("/home/user/.keys/cluster.pfx", ContentRoot);

        Assert.Equal("/home/user/.keys/cluster.pfx", resolved);
    }

    [Fact]
    public void FullyQualifiedWindowsPath_IsUnchangedOnWindows()
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        var resolved = CertFilePathResolver.Resolve(@"C:\keys\cluster.pfx", @"D:\app");

        Assert.Equal(@"C:\keys\cluster.pfx", resolved);
    }
}
