using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SetPacketQueueSizeOptionsInternal : ISettable<SetPacketQueueSizeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private ulong m_IncomingPacketQueueMaxSizeBytes;

		private ulong m_OutgoingPacketQueueMaxSizeBytes;

		public ulong IncomingPacketQueueMaxSizeBytes
		{
			set
			{
				this.m_IncomingPacketQueueMaxSizeBytes = value;
			}
		}

		public ulong OutgoingPacketQueueMaxSizeBytes
		{
			set
			{
				this.m_OutgoingPacketQueueMaxSizeBytes = value;
			}
		}

		public void Set(ref SetPacketQueueSizeOptions other)
		{
			this.m_ApiVersion = 1;
			this.IncomingPacketQueueMaxSizeBytes = other.IncomingPacketQueueMaxSizeBytes;
			this.OutgoingPacketQueueMaxSizeBytes = other.OutgoingPacketQueueMaxSizeBytes;
		}

		public void Set(ref SetPacketQueueSizeOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.IncomingPacketQueueMaxSizeBytes = other.Value.IncomingPacketQueueMaxSizeBytes;
				this.OutgoingPacketQueueMaxSizeBytes = other.Value.OutgoingPacketQueueMaxSizeBytes;
			}
		}

		public void Dispose()
		{
		}
	}
}
