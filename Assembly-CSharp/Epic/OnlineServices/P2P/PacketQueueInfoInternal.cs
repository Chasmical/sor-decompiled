using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct PacketQueueInfoInternal : IGettable<PacketQueueInfo>, ISettable<PacketQueueInfo>, IDisposable
	{
		private ulong m_IncomingPacketQueueMaxSizeBytes;

		private ulong m_IncomingPacketQueueCurrentSizeBytes;

		private ulong m_IncomingPacketQueueCurrentPacketCount;

		private ulong m_OutgoingPacketQueueMaxSizeBytes;

		private ulong m_OutgoingPacketQueueCurrentSizeBytes;

		private ulong m_OutgoingPacketQueueCurrentPacketCount;

		public ulong IncomingPacketQueueMaxSizeBytes
		{
			get
			{
				return this.m_IncomingPacketQueueMaxSizeBytes;
			}
			set
			{
				this.m_IncomingPacketQueueMaxSizeBytes = value;
			}
		}

		public ulong IncomingPacketQueueCurrentSizeBytes
		{
			get
			{
				return this.m_IncomingPacketQueueCurrentSizeBytes;
			}
			set
			{
				this.m_IncomingPacketQueueCurrentSizeBytes = value;
			}
		}

		public ulong IncomingPacketQueueCurrentPacketCount
		{
			get
			{
				return this.m_IncomingPacketQueueCurrentPacketCount;
			}
			set
			{
				this.m_IncomingPacketQueueCurrentPacketCount = value;
			}
		}

		public ulong OutgoingPacketQueueMaxSizeBytes
		{
			get
			{
				return this.m_OutgoingPacketQueueMaxSizeBytes;
			}
			set
			{
				this.m_OutgoingPacketQueueMaxSizeBytes = value;
			}
		}

		public ulong OutgoingPacketQueueCurrentSizeBytes
		{
			get
			{
				return this.m_OutgoingPacketQueueCurrentSizeBytes;
			}
			set
			{
				this.m_OutgoingPacketQueueCurrentSizeBytes = value;
			}
		}

		public ulong OutgoingPacketQueueCurrentPacketCount
		{
			get
			{
				return this.m_OutgoingPacketQueueCurrentPacketCount;
			}
			set
			{
				this.m_OutgoingPacketQueueCurrentPacketCount = value;
			}
		}

		public void Set(ref PacketQueueInfo other)
		{
			this.IncomingPacketQueueMaxSizeBytes = other.IncomingPacketQueueMaxSizeBytes;
			this.IncomingPacketQueueCurrentSizeBytes = other.IncomingPacketQueueCurrentSizeBytes;
			this.IncomingPacketQueueCurrentPacketCount = other.IncomingPacketQueueCurrentPacketCount;
			this.OutgoingPacketQueueMaxSizeBytes = other.OutgoingPacketQueueMaxSizeBytes;
			this.OutgoingPacketQueueCurrentSizeBytes = other.OutgoingPacketQueueCurrentSizeBytes;
			this.OutgoingPacketQueueCurrentPacketCount = other.OutgoingPacketQueueCurrentPacketCount;
		}

		public void Set(ref PacketQueueInfo? other)
		{
			if (other != null)
			{
				this.IncomingPacketQueueMaxSizeBytes = other.Value.IncomingPacketQueueMaxSizeBytes;
				this.IncomingPacketQueueCurrentSizeBytes = other.Value.IncomingPacketQueueCurrentSizeBytes;
				this.IncomingPacketQueueCurrentPacketCount = other.Value.IncomingPacketQueueCurrentPacketCount;
				this.OutgoingPacketQueueMaxSizeBytes = other.Value.OutgoingPacketQueueMaxSizeBytes;
				this.OutgoingPacketQueueCurrentSizeBytes = other.Value.OutgoingPacketQueueCurrentSizeBytes;
				this.OutgoingPacketQueueCurrentPacketCount = other.Value.OutgoingPacketQueueCurrentPacketCount;
			}
		}

		public void Dispose()
		{
		}

		public void Get(out PacketQueueInfo output)
		{
			output = default(PacketQueueInfo);
			output.Set(ref this);
		}
	}
}
