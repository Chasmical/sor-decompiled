using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Leaderboards
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyLeaderboardUserScoreByUserIdOptionsInternal : ISettable<CopyLeaderboardUserScoreByUserIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		private IntPtr m_StatName;

		public ProductUserId UserId
		{
			set
			{
				Helper.Set(value, ref this.m_UserId);
			}
		}

		public Utf8String StatName
		{
			set
			{
				Helper.Set(value, ref this.m_StatName);
			}
		}

		public void Set(ref CopyLeaderboardUserScoreByUserIdOptions other)
		{
			this.m_ApiVersion = 1;
			this.UserId = other.UserId;
			this.StatName = other.StatName;
		}

		public void Set(ref CopyLeaderboardUserScoreByUserIdOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.UserId = other.Value.UserId;
				this.StatName = other.Value.StatName;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_UserId);
			Helper.Dispose(ref this.m_StatName);
		}
	}
}
