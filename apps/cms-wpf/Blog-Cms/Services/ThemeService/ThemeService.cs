namespace BlogCms.Services.ThemeService
{
    using Settings;
    using Stores.Tags.Settings;
    using Wpf.Ui.Appearance;
    using Wpf.Ui.Controls;

    public class ThemeService : IThemeService, IStartupInitializer
    {
        private readonly ISettingsStore _settingsStore;

        public ThemeService(ISettingsStore settingsStore)
        {
            _settingsStore = settingsStore;
        }

        public AppTheme CurrentTheme { get; private set; }

        public void SetTheme(AppTheme theme)
        {
            if (CurrentTheme == theme)
            {
                return;
            }

            CurrentTheme = theme;
            ApplyTheme(theme);
            SaveTheme(theme);
        }

        private void ApplyTheme(AppTheme theme)
        {
            switch (theme)
            {
                case AppTheme.System:
                    ApplicationThemeManager.ApplySystemTheme();
                    break;
                case AppTheme.Light:
                    ApplicationThemeManager.Apply(ApplicationTheme.Light, WindowBackdropType.None);
                    break;
                case AppTheme.Dark:
                    ApplicationThemeManager.Apply(ApplicationTheme.Dark, WindowBackdropType.None);
                    break;
            }
        }

        private void SaveTheme(AppTheme theme)
        {
            AppSettings settings = _settingsStore.Current;
            _settingsStore.Save(settings with
            {
                Appearance = settings.Appearance with
                {
                    Theme = theme
                }
            });
        }

        public void Initialize()
        {
            CurrentTheme = _settingsStore.Current.Appearance.Theme;
            ApplyTheme(CurrentTheme);
        }
    }
}