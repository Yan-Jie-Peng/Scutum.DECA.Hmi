namespace Scutum.Hmi.Loader.Models
{
    public class UpdateManifest
    {
        public string Product { get; set; }
        public string Version { get; set; }
        public string MinSupportedVersion { get; set; }
        public string ReleaseDate { get; set; }
        public bool Mandatory { get; set; }
        public string ReleaseNotes { get; set; }
        public string PackageUrl { get; set; }
        public long PackageSize { get; set; }
        public string Sha256 { get; set; }
        public string Channel { get; set; }
    }
}
