using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Leaderboards
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct GetLeaderboardUserScoreCountOptionsInternal : ISettable<GetLeaderboardUserScoreCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_StatName;

		public Utf8String StatName
		{
			set
			{
				Helper.Set(value, ref this.m_StatName);
			}
		}

		public void Set(ref GetLeaderboardUserScoreCountOptions other)
		{
			this.m_ApiVersion = 1;
			this.StatName = other.StatName;
		}

		public void Set(ref GetLeaderboardUserScoreCountOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.StatName = other.Value.StatName;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_StatName);
		}
	}
}
