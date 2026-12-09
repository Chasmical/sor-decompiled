using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LobbyModificationRemoveMemberAttributeOptionsInternal : ISettable<LobbyModificationRemoveMemberAttributeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Key;

		public Utf8String Key
		{
			set
			{
				Helper.Set(value, ref this.m_Key);
			}
		}

		public void Set(ref LobbyModificationRemoveMemberAttributeOptions other)
		{
			this.m_ApiVersion = 1;
			this.Key = other.Key;
		}

		public void Set(ref LobbyModificationRemoveMemberAttributeOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Key = other.Value.Key;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Key);
		}
	}
}
