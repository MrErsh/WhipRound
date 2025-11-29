using Windows.ApplicationModel.Resources;
using Windows.ApplicationModel.Resources.Core;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using WhipRound.Services;

namespace WhipRound.Localization 
{
	public class Strings 
	{
		private static readonly ResourceLoader ResourceLoader; 
 
		static Strings() 
		{
			try
			{
				ResourceLoader = ResourceLoader.GetForViewIndependentUse("Strings");
			}
			catch (TypeInitializationException ex)
			{
				throw new Exception("Unable to locate the .resw file with the name: Strings.resw", ex);
			}
		}

		private static string RetrieveString(string resourceKey)
		{
			return ResourceLoader.GetString(resourceKey);
		}

		public static string AboutCreatedBy => RetrieveString("AboutCreatedBy");
		public static string AboutSendFeedback => RetrieveString("AboutSendFeedback");
		public static string InputAmount => RetrieveString("InputAmount");
		public static string InputName => RetrieveString("InputName");
		public static string MainAboutCommandTitle => RetrieveString("MainAboutCommandTitle");
		public static string MainPivotInput => RetrieveString("MainPivotInput");
		public static string MainPivotResult => RetrieveString("MainPivotResult");
		public static string MainSettingsCommandTitle => RetrieveString("MainSettingsCommandTitle");
		public static string MainShareCommandTitle => RetrieveString("MainShareCommandTitle");
		public static string ResultCreditor => RetrieveString("ResultCreditor");
		public static string ResultDebt => RetrieveString("ResultDebt");
		public static string ResultDebtor => RetrieveString("ResultDebtor");
		public static string ResultPerPerson => RetrieveString("ResultPerPerson");
		public static string ResultsNoDebts => RetrieveString("ResultsNoDebts");
		public static string ResultTotalAmount => RetrieveString("ResultTotalAmount");
		public static string SettingsAboutTabTitle => RetrieveString("SettingsAboutTabTitle");
		public static string SettingsLanguage => RetrieveString("SettingsLanguage");
		public static string SettingsParamsTabTitle => RetrieveString("SettingsParamsTabTitle");
		public static string SettingsTheme => RetrieveString("SettingsTheme");
		public static string SettingsThemeDark => RetrieveString("SettingsThemeDark");
		public static string SettingsThemeLight => RetrieveString("SettingsThemeLight");
		public static string SettingsTitle => RetrieveString("SettingsTitle");
		
	}

	public class BindableStrings : INotifyPropertyChanged
	{
		private static readonly Lazy<BindableStrings> InstanceInternal = 
			new Lazy<BindableStrings>(() => new BindableStrings());

		public static BindableStrings Instance => InstanceInternal.Value;
		
		private readonly ResourceContext _independentResourceContext;

		private BindableStrings()
		{
			_independentResourceContext = ResourceContext.GetForViewIndependentUse();
		}

		public event PropertyChangedEventHandler PropertyChanged;

		private void TriggerUpdateBindings()
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
		}

		public async void Update(string newLanguage)
		{
			//todo: log
			while (true)
			{
				if (_independentResourceContext.Languages[0] == newLanguage)
				{
					DispatcherHelper.InvokeOnUi(TriggerUpdateBindings);
					break;
				}
				await Task.Delay(100);
			}
		}
		public string AboutCreatedBy => Strings.AboutCreatedBy;
		public string AboutSendFeedback => Strings.AboutSendFeedback;
		public string InputAmount => Strings.InputAmount;
		public string InputName => Strings.InputName;
		public string MainAboutCommandTitle => Strings.MainAboutCommandTitle;
		public string MainPivotInput => Strings.MainPivotInput;
		public string MainPivotResult => Strings.MainPivotResult;
		public string MainSettingsCommandTitle => Strings.MainSettingsCommandTitle;
		public string MainShareCommandTitle => Strings.MainShareCommandTitle;
		public string ResultCreditor => Strings.ResultCreditor;
		public string ResultDebt => Strings.ResultDebt;
		public string ResultDebtor => Strings.ResultDebtor;
		public string ResultPerPerson => Strings.ResultPerPerson;
		public string ResultsNoDebts => Strings.ResultsNoDebts;
		public string ResultTotalAmount => Strings.ResultTotalAmount;
		public string SettingsAboutTabTitle => Strings.SettingsAboutTabTitle;
		public string SettingsLanguage => Strings.SettingsLanguage;
		public string SettingsParamsTabTitle => Strings.SettingsParamsTabTitle;
		public string SettingsTheme => Strings.SettingsTheme;
		public string SettingsThemeDark => Strings.SettingsThemeDark;
		public string SettingsThemeLight => Strings.SettingsThemeLight;
		public string SettingsTitle => Strings.SettingsTitle;
	}
}
