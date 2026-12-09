using System;

namespace Epic.OnlineServices.Auth
{
	public struct LoginStatusChangedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public EpicAccountId LocalUserId { readonly get; set; }

		public LoginStatus PrevStatus { readonly get; set; }

		public LoginStatus CurrentStatus { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref LoginStatusChangedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.PrevStatus = other.PrevStatus;
			this.CurrentStatus = other.CurrentStatus;
		}
	}
}
