using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LobbyDetailsGetLobbyOwnerOptionsInternal : ISettable<LobbyDetailsGetLobbyOwnerOptions>, IDisposable
	{
		private int m_ApiVersion;

		public void Set(ref LobbyDetailsGetLobbyOwnerOptions other)
		{
			this.m_ApiVersion = 1;
		}

		public void Set(ref LobbyDetailsGetLobbyOwnerOptions? other)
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
