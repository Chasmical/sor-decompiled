using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LogPlayerSpawnOptionsInternal : ISettable<LogPlayerSpawnOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SpawnedPlayerHandle;

		private uint m_TeamId;

		private uint m_CharacterId;

		public IntPtr SpawnedPlayerHandle
		{
			set
			{
				this.m_SpawnedPlayerHandle = value;
			}
		}

		public uint TeamId
		{
			set
			{
				this.m_TeamId = value;
			}
		}

		public uint CharacterId
		{
			set
			{
				this.m_CharacterId = value;
			}
		}

		public void Set(ref LogPlayerSpawnOptions other)
		{
			this.m_ApiVersion = 1;
			this.SpawnedPlayerHandle = other.SpawnedPlayerHandle;
			this.TeamId = other.TeamId;
			this.CharacterId = other.CharacterId;
		}

		public void Set(ref LogPlayerSpawnOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.SpawnedPlayerHandle = other.Value.SpawnedPlayerHandle;
				this.TeamId = other.Value.TeamId;
				this.CharacterId = other.Value.CharacterId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_SpawnedPlayerHandle);
		}
	}
}
