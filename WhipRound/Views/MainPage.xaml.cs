using Windows.ApplicationModel.DataTransfer;
using Windows.UI.Xaml.Navigation;
using WhipRound.ViewModels;

namespace WhipRound.Views
{
	public sealed partial class MainPage
	{
		//todo: не нравится эта реализация шаринга. Для нескольких вьюх - дублирование кода.
		private DataTransferManager _dataTransferManager;

		public MainPage()
		{
			InitializeComponent();
			NavigationCacheMode = NavigationCacheMode.Enabled;
		}

		public MainViewModel ViewModel => DataContext as MainViewModel;

		private MainViewModel vm => ViewModel;

		protected override void OnNavigatedTo(NavigationEventArgs e)
		{
			base.OnNavigatedTo(e);
			_dataTransferManager = DataTransferManager.GetForCurrentView();
			_dataTransferManager.DataRequested += OnDataRequested;
		}

		protected override void OnNavigatedFrom(NavigationEventArgs e)
		{
			base.OnNavigatedFrom(e);
			_dataTransferManager.DataRequested -= OnDataRequested;
		}

		private void OnDataRequested(DataTransferManager sender, DataRequestedEventArgs args)
		{
			ViewModel.FillSharedContent(args.Request);
		}

		private void ShowShareUI()
		{
			DataTransferManager.ShowShareUI();
		}
	}
}