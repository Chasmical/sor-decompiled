using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SetGameSessionIdOptionsInternal : ISettable<SetGameSessionIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_GameSessionId;

		public Utf8String GameSessionId
		{
			set
			{
				Helper.Set(value, ref this.m_GameSessionId);
			}
		}

		public void Set(ref SetGameSessionIdOptions other)
		{
			this.m_ApiVersion = 1;
			this.GameSessionId = other.GameSessionId;
		}

		public void Set(ref SetGameSessionIdOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.GameSessionId = other.Value.GameSessionId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_GameSessionId);
		}
	}
}
