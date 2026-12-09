using System;

namespace Epic.OnlineServices.P2P
{
	public struct OnRemoteConnectionClosedInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public ProductUserId RemoteUserId { readonly get; set; }

		public SocketId? SocketId { readonly get; set; }

		public ConnectionClosedReason Reason { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref OnRemoteConnectionClosedInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.RemoteUserId = other.RemoteUserId;
			this.SocketId = other.SocketId;
			this.Reason = other.Reason;
		}
	}
}
