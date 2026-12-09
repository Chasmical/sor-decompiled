using System;

namespace Epic.OnlineServices.CustomInvites
{
	public struct RequestToJoinResponseReceivedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId FromUserId { readonly get; set; }

		public ProductUserId ToUserId { readonly get; set; }

		public RequestToJoinResponse Response { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref RequestToJoinResponseReceivedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.FromUserId = other.FromUserId;
			this.ToUserId = other.ToUserId;
			this.Response = other.Response;
		}
	}
}
