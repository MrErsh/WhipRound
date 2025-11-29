using WhipRound.ViewModels;

namespace WhipRound.Views
{
	public sealed partial class AboutView
	{
		public AboutView()
		{
			InitializeComponent();
		}

		public AboutPartViewModel vm => DataContext as AboutPartViewModel;
	}
}