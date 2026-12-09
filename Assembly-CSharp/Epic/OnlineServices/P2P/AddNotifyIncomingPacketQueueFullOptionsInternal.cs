using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct AddNotifyIncomingPacketQueueFullOptionsInternal : ISettable<AddNotifyIncomingPacketQueueFullOptions>, IDisposable
	{
		private int m_ApiVersion;

		public void Set(ref AddNotifyIncomingPacketQueueFullOptions other)
		{
			this.m_ApiVersion = 1;
		}

		public void Set(ref AddNotifyIncomingPacketQueueFullOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
			}
		}

		public void Dispose()
		{
		}
	}
}
