using System;

namespace Epic.OnlineServices.CustomInvites
{
	public struct OnRequestToJoinRejectedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref OnRequestToJoinRejectedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.TargetUserId = other.TargetUserId;
			this.LocalUserId = other.LocalUserId;
		}
	}
}
