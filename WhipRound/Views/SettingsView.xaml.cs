using WhipRound.ViewModels;

namespace WhipRound.Views
{
	public sealed partial class SettingsView
	{
		public SettingsView()
		{
			InitializeComponent();
		}

		public SettingsPartViewModel vm => DataContext as SettingsPartViewModel;
	}
}