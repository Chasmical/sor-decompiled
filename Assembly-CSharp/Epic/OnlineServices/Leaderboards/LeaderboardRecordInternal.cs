using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Leaderboards
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LeaderboardRecordInternal : IGettable<LeaderboardRecord>, ISettable<LeaderboardRecord>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		private uint m_Rank;

		private int m_Score;

		private IntPtr m_UserDisplayName;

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

		public uint Rank
		{
			get
			{
				return this.m_Rank;
			}
			set
			{
				this.m_Rank = value;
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

		public Utf8String UserDisplayName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_UserDisplayName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_UserDisplayName);
			}
		}

		public void Set(ref LeaderboardRecord other)
		{
			this.m_ApiVersion = 2;
			this.UserId = other.UserId;
			this.Rank = other.Rank;
			this.Score = other.Score;
			this.UserDisplayName = other.UserDisplayName;
		}

		public void Set(ref LeaderboardRecord? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.UserId = other.Value.UserId;
				this.Rank = other.Value.Rank;
				this.Score = other.Value.Score;
				this.UserDisplayName = other.Value.UserDisplayName;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_UserId);
			Helper.Dispose(ref this.m_UserDisplayName);
		}

		public void Get(out LeaderboardRecord output)
		{
			output = default(LeaderboardRecord);
			output.Set(ref this);
		}
	}
}
