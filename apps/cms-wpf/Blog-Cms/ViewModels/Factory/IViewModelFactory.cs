namespace BlogCms.ViewModels.Factory
{
	public interface IViewModelFactory
	{
		TViewModel Create<TViewModel>(params object[] parameters) where TViewModel : ViewModelBase;
	}
}