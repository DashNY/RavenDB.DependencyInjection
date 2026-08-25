using System;
using System.IO;

namespace Raven.DependencyInjection
{
    /// <summary>
    /// Resolves <see cref="RavenSettings.CertFilePath"/> against the user profile or content root.
    /// </summary>
    internal static class CertFilePathResolver
    {
        /// <summary>
        /// Resolves a certificate path to an absolute filesystem path.
        /// Home-relative values (<c>~</c>, <c>~/...</c>, <c>~\...</c>) use the current user profile.
        /// Fully qualified paths are used as-is. All other paths are relative to <paramref name="contentRootPath"/>.
        /// </summary>
        public static string Resolve(string certFilePath, string? contentRootPath)
        {
            if (string.IsNullOrWhiteSpace(certFilePath))
            {
                throw new ArgumentException("Certificate file path cannot be empty.", nameof(certFilePath));
            }

            var path = certFilePath.Trim();

            if (IsHomeRelative(path))
            {
                var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                if (string.IsNullOrEmpty(home))
                {
                    throw new InvalidOperationException("Cannot resolve '~' in CertFilePath because the user profile directory is unavailable.");
                }

                var rest = path.Length <= 2 ? string.Empty : path[2..];
                if (!string.IsNullOrEmpty(rest))
                {
                    rest = rest.Replace('\\', Path.DirectorySeparatorChar)
                        .Replace('/', Path.DirectorySeparatorChar);
                }

                path = string.IsNullOrEmpty(rest)
                    ? home
                    : Path.Combine(home, rest);
                return Path.GetFullPath(path);
            }

            if (Path.IsPathFullyQualified(path))
            {
                return Path.GetFullPath(path);
            }

            return Path.GetFullPath(Path.Combine(contentRootPath ?? string.Empty, path));
        }

        private static bool IsHomeRelative(string path)
        {
            if (path.Length == 0 || path[0] != '~')
            {
                return false;
            }

            return path.Length == 1 || path[1] == '/' || path[1] == '\\';
        }
    }
}
