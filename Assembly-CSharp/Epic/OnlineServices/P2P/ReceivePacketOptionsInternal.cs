using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct ReceivePacketOptionsInternal : IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private uint m_MaxDataSizeBytes;

		public IntPtr m_RequestedChannel;

		public ReceivePacketOptionsInternal(ref ReceivePacketOptions other)
		{
			this.m_ApiVersion = 2;
			this.m_RequestedChannel = IntPtr.Zero;
			if (other.RequestedChannel != null)
			{
				this.m_RequestedChannel = Helper.AddPinnedBuffer(other.m_RequestedChannel);
			}
			this.m_LocalUserId = other.LocalUserId.InnerHandle;
			this.m_MaxDataSizeBytes = other.MaxDataSizeBytes;
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_RequestedChannel);
		}
	}
}
