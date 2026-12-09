using System;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionInviteRejectedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public Utf8String InviteId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }

		public Utf8String SessionId { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref SessionInviteRejectedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.InviteId = other.InviteId;
			this.LocalUserId = other.LocalUserId;
			this.TargetUserId = other.TargetUserId;
			this.SessionId = other.SessionId;
		}
	}
}
