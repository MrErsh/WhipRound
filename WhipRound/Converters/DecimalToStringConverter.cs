using System;
using System.Globalization;
using Windows.UI.Xaml.Data;

namespace WhipRound.Converters
{
	public class DecimalToStringConverter : IValueConverter
	{
		//todo: можно вынети в параметр
		private const int DecimalPlaces = 2;

		public object Convert(object value, Type targetType, object parameter, string language)
		{
			var decimalValue = (decimal) value;
			return Math.Round(decimalValue, DecimalPlaces).ToString(CultureInfo.InvariantCulture);
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			var stringValue = value as string;
			if (stringValue != null)
			{
				stringValue = stringValue.Replace(',', '.');
				decimal decimalValue;
				
				if (decimal.TryParse(stringValue, NumberStyles.Any, CultureInfo.InvariantCulture, out decimalValue))
					return Math.Round(decimalValue, DecimalPlaces);
			}
			return 0m;
		}
	}
}