using System.Collections.Generic;
using System.Linq;
using Windows.ApplicationModel;
using Windows.UI.Xaml;
using WhipRound.Extensions;
using WhipRound.Services.SettingsServices;

namespace WhipRound.ViewModels
{
	public class SettingsPartViewModel : ViewModelLocalizedBase
	{
		private static readonly KeyValuePair<string, string>[] Languages =
		{
			new KeyValuePair<string, string>("en-US", "English"),
			new KeyValuePair<string, string>("ru", "Русский")
		};

		private readonly SettingsService _settings;

		private KeyValuePair<string, string> _selectedLanguage;

		public SettingsPartViewModel()
		{
			if (!DesignMode.DesignModeEnabled)
			{
				_settings = SettingsService.Instance;
				SelectedLanguage = AvaliableLanguages.FirstOrDefault(lang => lang.Key == _settings.Language);
			}
		}

		public bool UseLightThemeButton
		{
			get { return _settings.AppTheme.Equals(ApplicationTheme.Light); }
			set
			{
				_settings.AppTheme = value
					? ApplicationTheme.Light
					: ApplicationTheme.Dark;
				RaisePropertyChanged();
			}
		}

		public KeyValuePair<string, string>[] AvaliableLanguages => Languages;

		public KeyValuePair<string, string> SelectedLanguage
		{
			get { return _selectedLanguage; }
			set
			{
				if (!value.Key.IsNullOrEmpty())
				{
					_settings.Language = value.Key;
					Set(ref _selectedLanguage, value);
				}
			}
		}
	}
}