using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct PollStatusOptionsInternal : ISettable<PollStatusOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_OutMessageLength;

		public uint OutMessageLength
		{
			set
			{
				this.m_OutMessageLength = value;
			}
		}

		public void Set(ref PollStatusOptions other)
		{
			this.m_ApiVersion = 1;
			this.OutMessageLength = other.OutMessageLength;
		}

		public void Set(ref PollStatusOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.OutMessageLength = other.Value.OutMessageLength;
			}
		}

		public void Dispose()
		{
		}
	}
}
