using System.Text.RegularExpressions;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using WhipRound.Extensions;

namespace WhipRound.Controls
{
	public class Masking
	{
		public static readonly DependencyProperty RegexProperty = DependencyProperty.RegisterAttached(
			"Regex", 
			typeof(Regex), 
			typeof(Masking), 
			new PropertyMetadata(null, OnRegexChanged));

		public static void SetRegex(UIElement element, Regex value)
		{
			element.SetValue(RegexProperty, value);
		}

		public static Regex GetRegex(UIElement element)
		{
			return element.GetValue(RegexProperty) as Regex;
		}

		private static void OnRegexChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
		{
			var textBox = dependencyObject as TextBox;
			if (textBox == null)
				return;
			
			textBox.TextChanged -= TextBox_TextChanged_NotNullHandler;
			
			var regex = e.NewValue as Regex;
			
			textBox.SetValue(RegexProperty, regex);
			textBox.TextChanged += TextBox_TextChanged_NotNullHandler;
		}

		private static void TextBox_TextChanged_NotNullHandler(object sender, TextChangedEventArgs e)
		{
			var textbox = sender as TextBox;
			if (textbox == null)
				return;
			ValidateRegex(textbox);
		}

		private static void ValidateRegex(TextBox textbox)
		{
			var regex = GetRegex(textbox);
			if (regex == null)
				return;

			Validation.SetIsValid(textbox, !textbox.Text.IsNullOrEmpty() 
				&& regex.IsMatch(textbox.Text));
		}
	}
}