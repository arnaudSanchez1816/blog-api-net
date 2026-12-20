namespace BlogCms.Views
{
    using System.Windows.Controls;
    using ViewModels;

    public partial class TagListingView : UserControl, IView<TagListingViewModel>
    {
        public TagListingViewModel? ViewModel
        {
            get => DataContext as TagListingViewModel;
        }

        public TagListingView()
        {
            InitializeComponent();
        }
    }
}