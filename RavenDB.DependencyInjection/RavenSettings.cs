using Microsoft.Extensions.Hosting;
using System;

namespace Raven.DependencyInjection
{
    /// <summary>
    /// Contains settings for RavenDB, such as the URL to the database.
    /// </summary>
    public class RavenSettings
    {
        /// <summary>
        /// The URLs where the database resides.
        /// </summary>
        public string[] Urls { get; set; } = Array.Empty<string>();

        /// <summary>
        /// The name of the database.
        /// </summary>
        public string DatabaseName { get; set; } = string.Empty;

        /// <summary>
        /// The file path to the PFX certificate to use to connect to Raven.
        /// Relative paths are resolved against <see cref="IHostEnvironment.ContentRootPath"/>
        /// (for example, "foo.pfx" next to the deployed assemblies).
        /// Home-relative paths starting with <c>~/</c> or <c>~\</c> are resolved against the current user profile on Linux and Windows.
        /// Fully qualified paths are used as-is. If null or empty, no certificate will be used.
        /// </summary>
        public string? CertFilePath { get; set; }
        
        /// <summary>
        /// The password to use for the certificate.
        /// </summary>
        public string? CertPassword { get; set; }
    }
}