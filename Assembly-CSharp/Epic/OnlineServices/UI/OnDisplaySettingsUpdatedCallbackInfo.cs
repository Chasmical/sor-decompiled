using System;

namespace Epic.OnlineServices.UI
{
	public struct OnDisplaySettingsUpdatedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public bool IsVisible { readonly get; set; }

		public bool IsExclusiveInput { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref OnDisplaySettingsUpdatedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.IsVisible = other.IsVisible;
			this.IsExclusiveInput = other.IsExclusiveInput;
		}
	}
}
