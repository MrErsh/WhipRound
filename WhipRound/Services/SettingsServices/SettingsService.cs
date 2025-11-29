using System;
using Template10.Common;
using Template10.Utils;
using Windows.UI.Xaml;
using Template10.Services.SettingsService;
using WhipRound.Localization;

namespace WhipRound.Services.SettingsServices
{
    public class SettingsService
    {
	    readonly ISettingsHelper _settingsHelper;

		private static readonly Lazy<SettingsService> InstanceInternal =
			new Lazy<SettingsService>(() => new SettingsService());

		public static SettingsService Instance => InstanceInternal.Value;

		private SettingsService()
        {
            _settingsHelper = new SettingsHelper();
        }

	    public ApplicationTheme AppTheme
	    {
		    get
		    {
			    var theme = ApplicationTheme.Light;
			    var value = _settingsHelper.Read(nameof(AppTheme), theme.ToString());
			    return Enum.TryParse(value, out theme) ? theme : ApplicationTheme.Dark;
		    }
		    set
		    {
			    _settingsHelper.Write(nameof(AppTheme), value.ToString());
			    var frameworkElement = Window.Current.Content as FrameworkElement;
			    if (frameworkElement != null)
				    frameworkElement.RequestedTheme = value.ToElementTheme();
		    }
	    }

        public TimeSpan CacheMaxDuration
        {
            get { return _settingsHelper.Read(nameof(CacheMaxDuration), TimeSpan.FromDays(2)); }
            set
            {
                _settingsHelper.Write(nameof(CacheMaxDuration), value);
                BootStrapper.Current.CacheMaxDuration = value;
            }
        }

	    public string Language
	    {
		    get { return Windows.Globalization.ApplicationLanguages.Languages[0]; }
		    set
		    {
				if (Windows.Globalization.ApplicationLanguages.Languages[0] != value)
			    {
					Windows.Globalization.ApplicationLanguages.PrimaryLanguageOverride = value;
					BindableStrings.Instance.Update(value);
			    }
		    }
	    }
	}
}

