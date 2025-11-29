using System;
using System.Globalization;
using System.Text;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Email;
using Windows.Security.ExchangeActiveSyncProvisioning;
using Windows.System.Profile;

namespace WhipRound.ViewModels
{
	public class AboutPartViewModel : ViewModelLocalizedBase
	{
		public const string DeveloperEmail = "mrersh.apps@outlook.com";

		public Uri Logo => Package.Current.Logo;

		public string DisplayName => Package.Current.DisplayName;

		public string Publisher => Package.Current.PublisherDisplayName;

		public string CreatorName => "MrErsh";

		public string Version
		{
			get
			{
				var v = Package.Current.Id.Version;
				return $"{v.Major}.{v.Minor}.{v.Build}.{v.Revision}";
			}
		}

		public void SendFeedback() => ComposeEmail();

		private void ComposeEmail()
		{
			var emailMessage = new EmailMessage
			{
				Subject = "[FEEDBACK] WhipRound",
				To = {new EmailRecipient(DeveloperEmail)},
				Body = BuildFeedBackMessage()
			};
			EmailManager.ShowComposeNewEmailAsync(emailMessage).GetResults();
		}

		private string BuildFeedBackMessage()
		{
			var eas = new EasClientDeviceInformation();
			var sb = new StringBuilder();
			sb.AppendLine("Hello!");
			sb.AppendLine();
			sb.AppendLine();
			sb.AppendLine("<your feedback here>");
			sb.AppendLine();
			sb.AppendLine();
			sb.AppendLine("-----------------------------------");
			sb.AppendLine($"[Application]:[{DisplayName}]");
			sb.AppendLine($"[Version]:[{Version}]");
			sb.AppendLine($"[Culture]:[{CultureInfo.CurrentCulture}]");
			sb.AppendLine($"[System version]:[{GetSystemVersionString()}]");
			sb.AppendLine($"[System architecture]:[{Package.Current.Id.Architecture}]");
			sb.AppendLine($"[Device family]:[{AnalyticsInfo.VersionInfo.DeviceFamilyVersion}]");
			sb.AppendLine($"[Device model]:[{eas.SystemProductName}]");
			sb.AppendLine($"[Device manufacturer]:[{eas.SystemManufacturer}]");
			sb.AppendLine("-----------------------------------");

			return sb.ToString();
		}

		private string GetSystemVersionString()
		{
			var sv = AnalyticsInfo.VersionInfo.DeviceFamilyVersion;
			var v = ulong.Parse(sv);
			var v1 = (v & 0xFFFF000000000000L) >> 48;
			var v2 = (v & 0x0000FFFF00000000L) >> 32;
			var v3 = (v & 0x00000000FFFF0000L) >> 16;
			var v4 = v & 0x000000000000FFFFL;
			return $"{v1}.{v2}.{v3}.{v4}";
		}
	}
}