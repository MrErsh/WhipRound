using Windows.UI.Xaml.Navigation;
using Template10.Services.SerializationService;
using WhipRound.ViewModels;

namespace WhipRound.Views
{
	public sealed partial class SettingsPage
	{
		private readonly ISerializationService _serializationService;

		public SettingsPage()
		{
			InitializeComponent();
			NavigationCacheMode = NavigationCacheMode.Required;
			_serializationService = SerializationService.Json;
		}

		private SettingsPageViewModel vm => DataContext as SettingsPageViewModel;

		protected override void OnNavigatedTo(NavigationEventArgs e)
		{
			var index = int.Parse(_serializationService.Deserialize(e.Parameter?.ToString()).ToString());
			MyPivot.SelectedIndex = index;
		}
	}
}