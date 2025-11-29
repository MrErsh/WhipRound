using Microsoft.VisualStudio.TestPlatform.UnitTestFramework;
using WhipRound.Controls;

namespace Tests.Controls
{
	[TestClass]
	public class RegexProviderTests
	{
		private readonly RegexProvider _regexProvider = new RegexProvider();

		[DataRow("12,,")]
		[DataRow("12as")]
		[DataRow("12..")]
		[DataRow("12345678901")]
		[TestMethod]
		public void Decimal_should_not_match(string str)
		{
			var result = _regexProvider.Decimal.IsMatch(str);

			Assert.IsFalse(result);
		}

		[DataRow("12")]
		[DataRow("12.")]
		[DataRow("12.123")]
		[DataRow("12,123")]
		[DataRow("1234567890")]
		[TestMethod]
		public void Decimal_should_match(string str)
		{
			var result = _regexProvider.Decimal.IsMatch(str);

			Assert.IsTrue(result);
		}
	}
}