using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct AddNotifyLobbyInviteRejectedOptionsInternal : ISettable<AddNotifyLobbyInviteRejectedOptions>, IDisposable
	{
		private int m_ApiVersion;

		public void Set(ref AddNotifyLobbyInviteRejectedOptions other)
		{
			this.m_ApiVersion = 1;
		}

		public void Set(ref AddNotifyLobbyInviteRejectedOptions? other)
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
