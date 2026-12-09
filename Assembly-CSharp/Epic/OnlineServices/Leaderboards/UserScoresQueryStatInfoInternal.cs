using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Leaderboards
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct UserScoresQueryStatInfoInternal : IGettable<UserScoresQueryStatInfo>, ISettable<UserScoresQueryStatInfo>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_StatName;

		private LeaderboardAggregation m_Aggregation;

		public Utf8String StatName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_StatName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_StatName);
			}
		}

		public LeaderboardAggregation Aggregation
		{
			get
			{
				return this.m_Aggregation;
			}
			set
			{
				this.m_Aggregation = value;
			}
		}

		public void Set(ref UserScoresQueryStatInfo other)
		{
			this.m_ApiVersion = 1;
			this.StatName = other.StatName;
			this.Aggregation = other.Aggregation;
		}

		public void Set(ref UserScoresQueryStatInfo? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.StatName = other.Value.StatName;
				this.Aggregation = other.Value.Aggregation;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_StatName);
		}

		public void Get(out UserScoresQueryStatInfo output)
		{
			output = default(UserScoresQueryStatInfo);
			output.Set(ref this);
		}
	}
}
