namespace DesignPatterns.FormForge
{
    // Singleton: the whole application shares one settings object.
    // Lazy<T> creates it on first use and is safe with multiple threads.
    internal sealed class FormForgeSettings
    {
        private static readonly Lazy<FormForgeSettings> instance =
            new Lazy<FormForgeSettings>(() => new FormForgeSettings());

        public static FormForgeSettings Instance => instance.Value;

        public string AllowedDomain { get; } = "example.com";
        public int MonthlyQuota { get; } = 1;

        private FormForgeSettings()
        {
            Console.WriteLine("Settings loaded.");
        }
    }
}
