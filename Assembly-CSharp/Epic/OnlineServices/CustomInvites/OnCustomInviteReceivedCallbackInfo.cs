using System;

namespace Epic.OnlineServices.CustomInvites
{
	public struct OnCustomInviteReceivedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String CustomInviteId { readonly get; set; }

		public Utf8String Payload { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref OnCustomInviteReceivedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.TargetUserId = other.TargetUserId;
			this.LocalUserId = other.LocalUserId;
			this.CustomInviteId = other.CustomInviteId;
			this.Payload = other.Payload;
		}
	}
}
