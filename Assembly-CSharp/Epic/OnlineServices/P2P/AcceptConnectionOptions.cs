using System;

namespace Epic.OnlineServices.P2P
{
	public struct AcceptConnectionOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public ProductUserId RemoteUserId { readonly get; set; }

		public SocketId? SocketId { readonly get; set; }
	}
}
