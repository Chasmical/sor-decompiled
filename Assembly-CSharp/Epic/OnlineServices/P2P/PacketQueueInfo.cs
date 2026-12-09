using System;

namespace Epic.OnlineServices.P2P
{
	public struct PacketQueueInfo
	{
		public ulong IncomingPacketQueueMaxSizeBytes { readonly get; set; }

		public ulong IncomingPacketQueueCurrentSizeBytes { readonly get; set; }

		public ulong IncomingPacketQueueCurrentPacketCount { readonly get; set; }

		public ulong OutgoingPacketQueueMaxSizeBytes { readonly get; set; }

		public ulong OutgoingPacketQueueCurrentSizeBytes { readonly get; set; }

		public ulong OutgoingPacketQueueCurrentPacketCount { readonly get; set; }

		internal void Set(ref PacketQueueInfoInternal other)
		{
			this.IncomingPacketQueueMaxSizeBytes = other.IncomingPacketQueueMaxSizeBytes;
			this.IncomingPacketQueueCurrentSizeBytes = other.IncomingPacketQueueCurrentSizeBytes;
			this.IncomingPacketQueueCurrentPacketCount = other.IncomingPacketQueueCurrentPacketCount;
			this.OutgoingPacketQueueMaxSizeBytes = other.OutgoingPacketQueueMaxSizeBytes;
			this.OutgoingPacketQueueCurrentSizeBytes = other.OutgoingPacketQueueCurrentSizeBytes;
			this.OutgoingPacketQueueCurrentPacketCount = other.OutgoingPacketQueueCurrentPacketCount;
		}
	}
}
