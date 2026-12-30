namespace BlogCms.Settings
{
    public sealed record AppSettings
    {
        public AppearanceSettings Appearance { get; init; } = new AppearanceSettings();
    }
}