using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyLobbyDetailsHandleByInviteIdOptionsInternal : ISettable<CopyLobbyDetailsHandleByInviteIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_InviteId;

		public Utf8String InviteId
		{
			set
			{
				Helper.Set(value, ref this.m_InviteId);
			}
		}

		public void Set(ref CopyLobbyDetailsHandleByInviteIdOptions other)
		{
			this.m_ApiVersion = 1;
			this.InviteId = other.InviteId;
		}

		public void Set(ref CopyLobbyDetailsHandleByInviteIdOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.InviteId = other.Value.InviteId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_InviteId);
		}
	}
}
