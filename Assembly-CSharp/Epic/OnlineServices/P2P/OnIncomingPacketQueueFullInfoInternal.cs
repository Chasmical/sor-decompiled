using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct OnIncomingPacketQueueFullInfoInternal : ICallbackInfoInternal, IGettable<OnIncomingPacketQueueFullInfo>, ISettable<OnIncomingPacketQueueFullInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private ulong m_PacketQueueMaxSizeBytes;

		private ulong m_PacketQueueCurrentSizeBytes;

		private IntPtr m_OverflowPacketLocalUserId;

		private byte m_OverflowPacketChannel;

		private uint m_OverflowPacketSizeBytes;

		public object ClientData
		{
			get
			{
				object obj;
				Helper.Get(this.m_ClientData, out obj);
				return obj;
			}
			set
			{
				Helper.Set(value, ref this.m_ClientData);
			}
		}

		public IntPtr ClientDataAddress
		{
			get
			{
				return this.m_ClientData;
			}
		}

		public ulong PacketQueueMaxSizeBytes
		{
			get
			{
				return this.m_PacketQueueMaxSizeBytes;
			}
			set
			{
				this.m_PacketQueueMaxSizeBytes = value;
			}
		}

		public ulong PacketQueueCurrentSizeBytes
		{
			get
			{
				return this.m_PacketQueueCurrentSizeBytes;
			}
			set
			{
				this.m_PacketQueueCurrentSizeBytes = value;
			}
		}

		public ProductUserId OverflowPacketLocalUserId
		{
			get
			{
				ProductUserId productUserId;
				Helper.Get<ProductUserId>(this.m_OverflowPacketLocalUserId, out productUserId);
				return productUserId;
			}
			set
			{
				Helper.Set(value, ref this.m_OverflowPacketLocalUserId);
			}
		}

		public byte OverflowPacketChannel
		{
			get
			{
				return this.m_OverflowPacketChannel;
			}
			set
			{
				this.m_OverflowPacketChannel = value;
			}
		}

		public uint OverflowPacketSizeBytes
		{
			get
			{
				return this.m_OverflowPacketSizeBytes;
			}
			set
			{
				this.m_OverflowPacketSizeBytes = value;
			}
		}

		public void Set(ref OnIncomingPacketQueueFullInfo other)
		{
			this.ClientData = other.ClientData;
			this.PacketQueueMaxSizeBytes = other.PacketQueueMaxSizeBytes;
			this.PacketQueueCurrentSizeBytes = other.PacketQueueCurrentSizeBytes;
			this.OverflowPacketLocalUserId = other.OverflowPacketLocalUserId;
			this.OverflowPacketChannel = other.OverflowPacketChannel;
			this.OverflowPacketSizeBytes = other.OverflowPacketSizeBytes;
		}

		public void Set(ref OnIncomingPacketQueueFullInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.PacketQueueMaxSizeBytes = other.Value.PacketQueueMaxSizeBytes;
				this.PacketQueueCurrentSizeBytes = other.Value.PacketQueueCurrentSizeBytes;
				this.OverflowPacketLocalUserId = other.Value.OverflowPacketLocalUserId;
				this.OverflowPacketChannel = other.Value.OverflowPacketChannel;
				this.OverflowPacketSizeBytes = other.Value.OverflowPacketSizeBytes;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_OverflowPacketLocalUserId);
		}

		public void Get(out OnIncomingPacketQueueFullInfo output)
		{
			output = default(OnIncomingPacketQueueFullInfo);
			output.Set(ref this);
		}
	}
}
