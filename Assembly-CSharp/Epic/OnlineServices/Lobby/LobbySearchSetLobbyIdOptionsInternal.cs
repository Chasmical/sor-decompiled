using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LobbySearchSetLobbyIdOptionsInternal : ISettable<LobbySearchSetLobbyIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LobbyId;

		public Utf8String LobbyId
		{
			set
			{
				Helper.Set(value, ref this.m_LobbyId);
			}
		}

		public void Set(ref LobbySearchSetLobbyIdOptions other)
		{
			this.m_ApiVersion = 1;
			this.LobbyId = other.LobbyId;
		}

		public void Set(ref LobbySearchSetLobbyIdOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.LobbyId = other.Value.LobbyId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LobbyId);
		}
	}
}
