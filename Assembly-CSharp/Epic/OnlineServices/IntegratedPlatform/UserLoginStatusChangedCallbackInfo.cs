using System;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public struct UserLoginStatusChangedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public Utf8String PlatformType { readonly get; set; }

		public Utf8String LocalPlatformUserId { readonly get; set; }

		public EpicAccountId AccountId { readonly get; set; }

		public ProductUserId ProductUserId { readonly get; set; }

		public LoginStatus PreviousLoginStatus { readonly get; set; }

		public LoginStatus CurrentLoginStatus { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref UserLoginStatusChangedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.PlatformType = other.PlatformType;
			this.LocalPlatformUserId = other.LocalPlatformUserId;
			this.AccountId = other.AccountId;
			this.ProductUserId = other.ProductUserId;
			this.PreviousLoginStatus = other.PreviousLoginStatus;
			this.CurrentLoginStatus = other.CurrentLoginStatus;
		}
	}
}
