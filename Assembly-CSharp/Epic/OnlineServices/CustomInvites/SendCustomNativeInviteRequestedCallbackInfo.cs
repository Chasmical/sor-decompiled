using System;

namespace Epic.OnlineServices.CustomInvites
{
	public struct SendCustomNativeInviteRequestedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ulong UiEventId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String TargetNativeAccountType { readonly get; set; }

		public Utf8String TargetUserNativeAccountId { readonly get; set; }

		public Utf8String InviteId { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref SendCustomNativeInviteRequestedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.UiEventId = other.UiEventId;
			this.LocalUserId = other.LocalUserId;
			this.TargetNativeAccountType = other.TargetNativeAccountType;
			this.TargetUserNativeAccountId = other.TargetUserNativeAccountId;
			this.InviteId = other.InviteId;
		}
	}
}
