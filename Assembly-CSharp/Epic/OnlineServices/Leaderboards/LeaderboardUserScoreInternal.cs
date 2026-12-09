using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Leaderboards
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LeaderboardUserScoreInternal : IGettable<LeaderboardUserScore>, ISettable<LeaderboardUserScore>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		private int m_Score;

		public ProductUserId UserId
		{
			get
			{
				ProductUserId productUserId;
				Helper.Get<ProductUserId>(this.m_UserId, out productUserId);
				return productUserId;
			}
			set
			{
				Helper.Set(value, ref this.m_UserId);
			}
		}

		public int Score
		{
			get
			{
				return this.m_Score;
			}
			set
			{
				this.m_Score = value;
			}
		}

		public void Set(ref LeaderboardUserScore other)
		{
			this.m_ApiVersion = 1;
			this.UserId = other.UserId;
			this.Score = other.Score;
		}

		public void Set(ref LeaderboardUserScore? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.UserId = other.Value.UserId;
				this.Score = other.Value.Score;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_UserId);
		}

		public void Get(out LeaderboardUserScore output)
		{
			output = default(LeaderboardUserScore);
			output.Set(ref this);
		}
	}
}
