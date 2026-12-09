using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct GetProtectMessageOutputLengthOptionsInternal : ISettable<GetProtectMessageOutputLengthOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_DataLengthBytes;

		public uint DataLengthBytes
		{
			set
			{
				this.m_DataLengthBytes = value;
			}
		}

		public void Set(ref GetProtectMessageOutputLengthOptions other)
		{
			this.m_ApiVersion = 1;
			this.DataLengthBytes = other.DataLengthBytes;
		}

		public void Set(ref GetProtectMessageOutputLengthOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.DataLengthBytes = other.Value.DataLengthBytes;
			}
		}

		public void Dispose()
		{
		}
	}
}
