using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct ReceiveMessageFromPeerOptionsInternal : ISettable<ReceiveMessageFromPeerOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PeerHandle;

		private uint m_DataLengthBytes;

		private IntPtr m_Data;

		public IntPtr PeerHandle
		{
			set
			{
				this.m_PeerHandle = value;
			}
		}

		public ArraySegment<byte> Data
		{
			set
			{
				Helper.Set(value, ref this.m_Data, out this.m_DataLengthBytes);
			}
		}

		public void Set(ref ReceiveMessageFromPeerOptions other)
		{
			this.m_ApiVersion = 1;
			this.PeerHandle = other.PeerHandle;
			this.Data = other.Data;
		}

		public void Set(ref ReceiveMessageFromPeerOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.PeerHandle = other.Value.PeerHandle;
				this.Data = other.Value.Data;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_PeerHandle);
			Helper.Dispose(ref this.m_Data);
		}
	}
}
