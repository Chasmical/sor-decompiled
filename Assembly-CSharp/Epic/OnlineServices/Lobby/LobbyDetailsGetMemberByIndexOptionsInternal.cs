using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LobbyDetailsGetMemberByIndexOptionsInternal : ISettable<LobbyDetailsGetMemberByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_MemberIndex;

		public uint MemberIndex
		{
			set
			{
				this.m_MemberIndex = value;
			}
		}

		public void Set(ref LobbyDetailsGetMemberByIndexOptions other)
		{
			this.m_ApiVersion = 1;
			this.MemberIndex = other.MemberIndex;
		}

		public void Set(ref LobbyDetailsGetMemberByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.MemberIndex = other.Value.MemberIndex;
			}
		}

		public void Dispose()
		{
		}
	}
}
