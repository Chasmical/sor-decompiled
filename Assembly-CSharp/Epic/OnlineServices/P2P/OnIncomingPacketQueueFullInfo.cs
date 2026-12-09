using System;

namespace Epic.OnlineServices.P2P
{
	public struct OnIncomingPacketQueueFullInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ulong PacketQueueMaxSizeBytes { readonly get; set; }

		public ulong PacketQueueCurrentSizeBytes { readonly get; set; }

		public ProductUserId OverflowPacketLocalUserId { readonly get; set; }

		public byte OverflowPacketChannel { readonly get; set; }

		public uint OverflowPacketSizeBytes { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref OnIncomingPacketQueueFullInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.PacketQueueMaxSizeBytes = other.PacketQueueMaxSizeBytes;
			this.PacketQueueCurrentSizeBytes = other.PacketQueueCurrentSizeBytes;
			this.OverflowPacketLocalUserId = other.OverflowPacketLocalUserId;
			this.OverflowPacketChannel = other.OverflowPacketChannel;
			this.OverflowPacketSizeBytes = other.OverflowPacketSizeBytes;
		}
	}
}
