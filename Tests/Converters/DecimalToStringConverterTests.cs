using System;
using Microsoft.VisualStudio.TestPlatform.UnitTestFramework;
using WhipRound.Converters;

namespace Tests.Converters
{
	[TestClass]
	public class DecimalToStringConverterTests
	{
		private readonly DecimalToStringConverter _converter = new DecimalToStringConverter();

		[TestMethod]
		[DataRow(12, "12")]
		[DataRow(12.115, "12.12")]
		public void Convert_should_convert_decimal_to_string(object value, string expected)
		{
			var result = _converter.Convert(Convert.ToDecimal(value), null, null, string.Empty);

			Assert.AreEqual(expected, result);
		}

		[TestMethod]
		[DataRow("12", 12)]
		[DataRow("12.115", 12.12)]
		[DataRow("12,115", 12.12)]
		[DataRow("", 0)]
		[DataRow("s", 0)]
		public void ConvertBack_should_convert_string_to_decimal(string value, object expected)
		{
			var result = _converter.ConvertBack(value, null, null, string.Empty);

			Assert.AreEqual(Convert.ToDecimal(expected), result);
		}
	}
}