using System;

namespace Epic.OnlineServices.P2P
{
	public struct SendPacketOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public ProductUserId RemoteUserId { readonly get; set; }

		public SocketId? SocketId { readonly get; set; }

		public byte Channel { readonly get; set; }

		public ArraySegment<byte> Data { readonly get; set; }

		public bool AllowDelayedDelivery { readonly get; set; }

		public PacketReliability Reliability { readonly get; set; }

		public bool DisableAutoAcceptConnection { readonly get; set; }
	}
}
