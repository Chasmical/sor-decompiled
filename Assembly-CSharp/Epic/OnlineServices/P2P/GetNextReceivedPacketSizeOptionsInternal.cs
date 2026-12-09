using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct GetNextReceivedPacketSizeOptionsInternal : ISettable<GetNextReceivedPacketSizeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RequestedChannel;

		public void Set(ref GetNextReceivedPacketSizeOptions other)
		{
			this.m_ApiVersion = 2;
			this.m_LocalUserId = other.LocalUserId.InnerHandle;
			this.m_RequestedChannel = IntPtr.Zero;
			if (other.RequestedChannel != null)
			{
				this.m_RequestedChannel = Helper.AddPinnedBuffer(other.m_RequestedChannel);
			}
		}

		public void Set(ref GetNextReceivedPacketSizeOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.m_LocalUserId = other.Value.LocalUserId.InnerHandle;
				this.m_RequestedChannel = IntPtr.Zero;
				if (other.Value.RequestedChannel != null)
				{
					this.m_RequestedChannel = Helper.AddPinnedBuffer(other.Value.m_RequestedChannel);
				}
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_RequestedChannel);
		}
	}
}
