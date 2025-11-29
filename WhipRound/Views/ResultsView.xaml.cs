using Windows.UI.Xaml.Navigation;
using WhipRound.ViewModels;

namespace WhipRound.Views
{
    public sealed partial class ResultsView
    {
        public ResultsView()
        {
            InitializeComponent();
            NavigationCacheMode = NavigationCacheMode.Enabled;
        }

        public MainViewModel ViewModel => DataContext as MainViewModel;

        private MainViewModel vm => ViewModel;
    }
}