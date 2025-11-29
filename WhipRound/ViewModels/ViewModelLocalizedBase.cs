using Template10.Mvvm;
using WhipRound.Localization;

namespace WhipRound.ViewModels
{
	public abstract class ViewModelLocalizedBase : ViewModelBase
	{
		public BindableStrings Strings => BindableStrings.Instance;
	}
}