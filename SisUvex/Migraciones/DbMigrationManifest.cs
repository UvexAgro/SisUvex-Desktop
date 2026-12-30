namespace SisUvex.Migraciones
{
    /// <summary>
    /// Contenido de DatabaseMigrations/manifest.json. Mismos nombres que DbMigrationManifest de SisUvex-Api.
    /// </summary>
    public sealed class DbMigrationManifest
    {
        public int PackageFormatVersion { get; set; }
        public string PackageId { get; set; } = "";
        public string ReleaseId { get; set; } = "";
        public string BaselineVersion { get; set; } = "";
        public string BaselineDescription { get; set; } = "";
        public string TargetVersion { get; set; } = "";
        public FlywayManifestOptions Flyway { get; set; } = new();
        public BaselineManifestInfo Baseline { get; set; } = new();
        public CompatibilityManifest Compatibility { get; set; } = new();
        public List<VerificationManifestFile> Verification { get; set; } = new();
        public List<MigrationManifestFile> Files { get; set; } = new();
    }

    public sealed class FlywayManifestOptions
    {
        public string Table { get; set; } = "";
        public string DefaultSchema { get; set; } = "";
    }

    public sealed class BaselineManifestInfo
    {
        public string SchemaFingerprintAlgorithm { get; set; } = "";
        public string SchemaFingerprint { get; set; } = "";
        public string BootstrapScript { get; set; } = "";
        public string BootstrapSha256 { get; set; } = "";
    }

    public sealed class CompatibilityManifest
    {
        public AppCompatibilityRange? Desktop { get; set; }
    }

    public sealed class AppCompatibilityRange
    {
        public string? Min { get; set; }
        public string? Max { get; set; }
    }

    public sealed class MigrationManifestFile
    {
        public string Path { get; set; } = "";
        public string File { get; set; } = "";
        public string Type { get; set; } = "";
        public string? Version { get; set; }
        public string Description { get; set; } = "";
        public string Sha256 { get; set; } = "";
    }

    public sealed class VerificationManifestFile
    {
        public string Path { get; set; } = "";
        public string Sha256 { get; set; } = "";
    }
}