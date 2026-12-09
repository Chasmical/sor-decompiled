using System;

namespace Epic.OnlineServices.Sessions
{
	public struct SendSessionNativeInviteRequestedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ulong UiEventId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String TargetNativeAccountType { readonly get; set; }

		public Utf8String TargetUserNativeAccountId { readonly get; set; }

		public Utf8String SessionId { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref SendSessionNativeInviteRequestedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.UiEventId = other.UiEventId;
			this.LocalUserId = other.LocalUserId;
			this.TargetNativeAccountType = other.TargetNativeAccountType;
			this.TargetUserNativeAccountId = other.TargetUserNativeAccountId;
			this.SessionId = other.SessionId;
		}
	}
}
