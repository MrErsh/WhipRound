using System.Text.RegularExpressions;

namespace WhipRound.Controls
{
	public class RegexProvider
	{
		private const string DecimalPattern = @"^(\d{0,10}((\.|\,){1}\d*)?)$";
		public Regex Decimal => new Regex(DecimalPattern, RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);
	}
}