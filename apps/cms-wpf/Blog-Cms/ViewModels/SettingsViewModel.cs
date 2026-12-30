namespace BlogCms.ViewModels
{
    using CommunityToolkit.Mvvm.ComponentModel;
    using Services.ThemeService;

    public partial class SettingsViewModel : NavigationPageViewModel
    {
        private readonly IThemeService _themeService;

        public override string Title
        {
            get => "Settings";
        }

        [ObservableProperty]
        public partial AppTheme AppTheme { get; set; }

        public AppTheme[] AvailableThemes { get; }

        public SettingsViewModel(IThemeService themeService)
        {
            _themeService = themeService;
            AppTheme = _themeService.CurrentTheme;
            AvailableThemes = Enum.GetValues<AppTheme>();
        }

        partial void OnAppThemeChanged(AppTheme value)
        {
            _themeService.SetTheme(value);
        }
    }
}