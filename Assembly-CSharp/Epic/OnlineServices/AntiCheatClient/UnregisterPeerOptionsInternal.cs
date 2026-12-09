using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct UnregisterPeerOptionsInternal : ISettable<UnregisterPeerOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PeerHandle;

		public IntPtr PeerHandle
		{
			set
			{
				this.m_PeerHandle = value;
			}
		}

		public void Set(ref UnregisterPeerOptions other)
		{
			this.m_ApiVersion = 1;
			this.PeerHandle = other.PeerHandle;
		}

		public void Set(ref UnregisterPeerOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.PeerHandle = other.Value.PeerHandle;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_PeerHandle);
		}
	}
}
