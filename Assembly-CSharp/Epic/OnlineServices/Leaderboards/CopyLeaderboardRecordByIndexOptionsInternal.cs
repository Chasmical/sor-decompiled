using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Leaderboards
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyLeaderboardRecordByIndexOptionsInternal : ISettable<CopyLeaderboardRecordByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_LeaderboardRecordIndex;

		public uint LeaderboardRecordIndex
		{
			set
			{
				this.m_LeaderboardRecordIndex = value;
			}
		}

		public void Set(ref CopyLeaderboardRecordByIndexOptions other)
		{
			this.m_ApiVersion = 2;
			this.LeaderboardRecordIndex = other.LeaderboardRecordIndex;
		}

		public void Set(ref CopyLeaderboardRecordByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.LeaderboardRecordIndex = other.Value.LeaderboardRecordIndex;
			}
		}

		public void Dispose()
		{
		}
	}
}
