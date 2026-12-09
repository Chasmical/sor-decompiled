using System;

namespace Epic.OnlineServices.CustomInvites
{
	public struct RequestToJoinReceivedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId FromUserId { readonly get; set; }

		public ProductUserId ToUserId { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref RequestToJoinReceivedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.FromUserId = other.FromUserId;
			this.ToUserId = other.ToUserId;
		}
	}
}
