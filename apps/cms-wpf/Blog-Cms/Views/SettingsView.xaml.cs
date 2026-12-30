namespace BlogCms.Views
{
    using System.Windows.Controls;
    using ViewModels;

    public partial class SettingsView : UserControl, IView<SettingsViewModel>
    {
        public SettingsView()
        {
            InitializeComponent();
        }

        public SettingsViewModel? ViewModel
        {
            get => DataContext as SettingsViewModel;
        }
    }
}