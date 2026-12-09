using System;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionInviteReceivedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }

		public Utf8String InviteId { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref SessionInviteReceivedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.TargetUserId = other.TargetUserId;
			this.InviteId = other.InviteId;
		}
	}
}
