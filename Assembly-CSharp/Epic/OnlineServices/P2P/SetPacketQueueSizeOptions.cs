using System;

namespace Epic.OnlineServices.P2P
{
	public struct SetPacketQueueSizeOptions
	{
		public ulong IncomingPacketQueueMaxSizeBytes { readonly get; set; }

		public ulong OutgoingPacketQueueMaxSizeBytes { readonly get; set; }
	}
}
