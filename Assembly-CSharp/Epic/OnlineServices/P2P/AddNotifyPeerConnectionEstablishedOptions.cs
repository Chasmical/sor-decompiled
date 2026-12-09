using System;

namespace Epic.OnlineServices.P2P
{
	public struct AddNotifyPeerConnectionEstablishedOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public SocketId? SocketId { readonly get; set; }
	}
}
