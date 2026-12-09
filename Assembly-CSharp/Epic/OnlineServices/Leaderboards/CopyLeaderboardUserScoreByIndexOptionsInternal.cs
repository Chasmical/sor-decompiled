using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Leaderboards
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyLeaderboardUserScoreByIndexOptionsInternal : ISettable<CopyLeaderboardUserScoreByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_LeaderboardUserScoreIndex;

		private IntPtr m_StatName;

		public uint LeaderboardUserScoreIndex
		{
			set
			{
				this.m_LeaderboardUserScoreIndex = value;
			}
		}

		public Utf8String StatName
		{
			set
			{
				Helper.Set(value, ref this.m_StatName);
			}
		}

		public void Set(ref CopyLeaderboardUserScoreByIndexOptions other)
		{
			this.m_ApiVersion = 1;
			this.LeaderboardUserScoreIndex = other.LeaderboardUserScoreIndex;
			this.StatName = other.StatName;
		}

		public void Set(ref CopyLeaderboardUserScoreByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.LeaderboardUserScoreIndex = other.Value.LeaderboardUserScoreIndex;
				this.StatName = other.Value.StatName;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_StatName);
		}
	}
}
