using System;
using Template10.Common;

namespace WhipRound.Services
{
	public static class DispatcherHelper
	{
		public static void InvokeOnUi(Action action)
		{
			if (action == null)
				throw new ArgumentNullException(nameof(action));
			if (DispatcherWrapper.Current().HasThreadAccess())
				action();
			else
				DispatcherWrapper.Current().DispatchAsync(action);
		}
	}
}