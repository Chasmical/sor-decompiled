using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SessionModificationSetMaxPlayersOptionsInternal : ISettable<SessionModificationSetMaxPlayersOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_MaxPlayers;

		public uint MaxPlayers
		{
			set
			{
				this.m_MaxPlayers = value;
			}
		}

		public void Set(ref SessionModificationSetMaxPlayersOptions other)
		{
			this.m_ApiVersion = 1;
			this.MaxPlayers = other.MaxPlayers;
		}

		public void Set(ref SessionModificationSetMaxPlayersOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.MaxPlayers = other.Value.MaxPlayers;
			}
		}

		public void Dispose()
		{
		}
	}
}
