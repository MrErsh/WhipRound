using Windows.UI.Xaml;

namespace WhipRound.Controls
{
	public class Validation
	{
		public static readonly DependencyProperty IsValidProperty = DependencyProperty.RegisterAttached(
			"IsValid",
			typeof (bool),
			typeof (Validation),
			new PropertyMetadata(true));

		public static void SetIsValid(UIElement element, bool value)
		{
			element.SetValue(IsValidProperty, value);
		}

		public static bool GetIsValid(UIElement element)
		{
			return (bool) element.GetValue(IsValidProperty);
		}
	}
}