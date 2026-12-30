namespace BlogCms.Settings
{
    using Services.ThemeService;

    public sealed record AppearanceSettings
    {
        public AppTheme Theme { get; init; } = AppTheme.System;
    }
}