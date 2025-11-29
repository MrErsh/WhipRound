using WhipRound.Services;

namespace WhipRound.ViewModels
{
	public class ViewModelLocator
	{
		public MainViewModel MainViewModel { get; } = new MainViewModel(new CalculationService());

		public SettingsPageViewModel SettingsPageViewModel { get; } = new SettingsPageViewModel();

		public SettingsPartViewModel SettingsPartViewModel { get; } = new SettingsPartViewModel();

		public AboutPartViewModel AboutPartViewModel { get; } = new AboutPartViewModel();
	}
}