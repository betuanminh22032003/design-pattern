// =============================================================
// SINGLETON PATTERN — LMS Configuration Manager
// =============================================================
// Scenario: Every microservice in our EdTech platform must read
// the same configuration (DB string, feature flags, etc.).
// We guarantee only ONE instance exists across the application.
// =============================================================

using System;

namespace DesignPatterns.Creational.Singleton
{
    // ── The Singleton ──────────────────────────────────────────
    public sealed class LmsConfig
    {
        // Lazy<T> guarantees thread-safety without explicit locks
        private static readonly Lazy<LmsConfig> _instance =
            new Lazy<LmsConfig>(() => new LmsConfig());

        public static LmsConfig Instance => _instance.Value;

        // Configuration properties
        public string DbConnectionString { get; private set; }
        public int MaxStudentsPerClass { get; private set; }
        public bool IsMaintenanceMode { get; set; }

        // Private constructor — no one else can create this
        private LmsConfig()
        {
            // Simulate loading from appsettings.json
            DbConnectionString = "Server=lms-db;Database=EdTech;Trusted_Connection=true;";
            MaxStudentsPerClass = 40;
            IsMaintenanceMode = false;
            Console.WriteLine("  [LmsConfig] Configuration loaded (this only happens ONCE).");
        }

        public void DisplaySettings()
        {
            Console.WriteLine($"  DB Connection : {DbConnectionString}");
            Console.WriteLine($"  Max Students  : {MaxStudentsPerClass}");
            Console.WriteLine($"  Maintenance   : {IsMaintenanceMode}");
        }
    }

    // ── Client Code ────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine(" SINGLETON — LMS Configuration Manager");
            Console.WriteLine("========================================\n");

            // Both services get the SAME instance
            Console.WriteLine("→ Enrollment Service reads config:");
            var config1 = LmsConfig.Instance;
            config1.DisplaySettings();

            Console.WriteLine("\n→ Grading Service reads config:");
            var config2 = LmsConfig.Instance;
            config2.DisplaySettings();

            // Prove they are the same reference
            Console.WriteLine($"\nSame instance? {ReferenceEquals(config1, config2)}"); // True

            // Change from one place, visible everywhere
            config1.IsMaintenanceMode = true;
            Console.WriteLine($"\nAfter toggling maintenance mode:");
            Console.WriteLine($"  config2.IsMaintenanceMode = {config2.IsMaintenanceMode}"); // True
        }
    }
}
