using System;

namespace Epic.OnlineServices.Connect
{
	public struct LoginStatusChangedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public LoginStatus PreviousStatus { readonly get; set; }

		public LoginStatus CurrentStatus { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref LoginStatusChangedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.PreviousStatus = other.PreviousStatus;
			this.CurrentStatus = other.CurrentStatus;
		}
	}
}
