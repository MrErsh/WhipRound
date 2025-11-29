using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Microsoft.Xaml.Interactivity;

namespace WhipRound.Controls
{
	public class PerCharUpdatePropertyBehavior : Behavior<TextBox>
	{
		public static readonly DependencyProperty PerCharUpdatedTextProperty =
			DependencyProperty.Register("PerCharUpdatedText",
				typeof (string),
				typeof (PerCharUpdatePropertyBehavior),
				new PropertyMetadata(null));

		public string PerCharUpdatedText
		{
			get { return (string)GetValue(PerCharUpdatedTextProperty); }
			set
			{
				AssociatedObject.Text = value;
				SetValue(PerCharUpdatedTextProperty, value);
			}
		}

		protected override void OnAttached()
		{
			base.OnAttached();
			AssociatedObject.TextChanged += TextBoxOnTextChanged;
		}

		protected override void OnDetaching()
		{
			base.OnDetaching();
			AssociatedObject.TextChanged -= TextBoxOnTextChanged;
		}

		private void TextBoxOnTextChanged(object sender, TextChangedEventArgs e)
		{
			var textbox = sender as TextBox;
			if (textbox == null)
				return;
			PerCharUpdatedText = textbox.Text;
		}
	}
}
