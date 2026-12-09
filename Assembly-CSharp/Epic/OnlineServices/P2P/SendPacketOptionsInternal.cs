using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SendPacketOptionsInternal : ISettable<SendPacketOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RemoteUserId;

		internal IntPtr m_SocketId;

		private byte m_Channel;

		private uint m_DataLengthBytes;

		private IntPtr m_Data;

		private int m_AllowDelayedDelivery;

		private PacketReliability m_Reliability;

		private int m_DisableAutoAcceptConnection;

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public ProductUserId RemoteUserId
		{
			set
			{
				Helper.Set(value, ref this.m_RemoteUserId);
			}
		}

		public byte Channel
		{
			set
			{
				this.m_Channel = value;
			}
		}

		public ArraySegment<byte> Data
		{
			set
			{
				Helper.Set(value, ref this.m_Data, out this.m_DataLengthBytes);
			}
		}

		public bool AllowDelayedDelivery
		{
			set
			{
				Helper.Set(value, ref this.m_AllowDelayedDelivery);
			}
		}

		public PacketReliability Reliability
		{
			set
			{
				this.m_Reliability = value;
			}
		}

		public bool DisableAutoAcceptConnection
		{
			set
			{
				Helper.Set(value, ref this.m_DisableAutoAcceptConnection);
			}
		}

		public void Set(ref SendPacketOptions other)
		{
			this.m_ApiVersion = 3;
			this.LocalUserId = other.LocalUserId;
			this.RemoteUserId = other.RemoteUserId;
			this.m_SocketId = IntPtr.Zero;
			if (other.SocketId != null)
			{
				this.m_SocketId = Helper.AddPinnedBuffer(other.SocketId.Value.m_AllBytes);
			}
			this.Channel = other.Channel;
			this.Data = other.Data;
			this.AllowDelayedDelivery = other.AllowDelayedDelivery;
			this.Reliability = other.Reliability;
			this.DisableAutoAcceptConnection = other.DisableAutoAcceptConnection;
		}

		public void Set(ref SendPacketOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.LocalUserId = other.Value.LocalUserId;
				this.RemoteUserId = other.Value.RemoteUserId;
				this.m_SocketId = IntPtr.Zero;
				if (other.Value.SocketId != null)
				{
					this.m_SocketId = Helper.AddPinnedBuffer(other.Value.SocketId.Value.m_AllBytes);
				}
				this.Channel = other.Value.Channel;
				this.Data = other.Value.Data;
				this.AllowDelayedDelivery = other.Value.AllowDelayedDelivery;
				this.Reliability = other.Value.Reliability;
				this.DisableAutoAcceptConnection = other.Value.DisableAutoAcceptConnection;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_RemoteUserId);
			Helper.Dispose(ref this.m_SocketId);
			Helper.Dispose(ref this.m_Data);
		}
	}
}
