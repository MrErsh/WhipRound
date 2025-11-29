using System.Threading.Tasks;
using Windows.ApplicationModel.Activation;
using Windows.UI.Xaml.Data;
using Template10.Common;
using WhipRound.Services.SettingsServices;
using WhipRound.Views;

namespace WhipRound
{
	/// Documentation on APIs used in this page:
	/// https://github.com/Windows-XAML/Template10/wiki
	[Bindable]
	sealed partial class App : BootStrapper
	{
		public App()
		{
			InitializeComponent();
			SplashFactory = e => new Splash(e);

			#region app settings

			// some settings must be set in app.constructor
			var settings = SettingsService.Instance;
			RequestedTheme = settings.AppTheme;
			CacheMaxDuration = settings.CacheMaxDuration;
			AutoSuspendAllFrames = true;
			AutoRestoreAfterTerminated = true;
			AutoExtendExecutionSession = true;

			#endregion
		}

		public override async Task OnStartAsync(StartKind startKind, IActivatedEventArgs args)
		{
			// TODO: add your long-running task here
			await NavigationService.NavigateAsync(typeof (MainPage));
		}
	}
}