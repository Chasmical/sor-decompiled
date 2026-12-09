using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Leaderboards
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QueryLeaderboardUserScoresOptionsInternal : ISettable<QueryLeaderboardUserScoresOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserIds;

		private uint m_UserIdsCount;

		private IntPtr m_StatInfo;

		private uint m_StatInfoCount;

		private long m_StartTime;

		private long m_EndTime;

		private IntPtr m_LocalUserId;

		public ProductUserId[] UserIds
		{
			set
			{
				Helper.Set<ProductUserId>(value, ref this.m_UserIds, out this.m_UserIdsCount);
			}
		}

		public UserScoresQueryStatInfo[] StatInfo
		{
			set
			{
				Helper.Set<UserScoresQueryStatInfo, UserScoresQueryStatInfoInternal>(ref value, ref this.m_StatInfo, out this.m_StatInfoCount);
			}
		}

		public DateTimeOffset? StartTime
		{
			set
			{
				Helper.Set(value, ref this.m_StartTime);
			}
		}

		public DateTimeOffset? EndTime
		{
			set
			{
				Helper.Set(value, ref this.m_EndTime);
			}
		}

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public void Set(ref QueryLeaderboardUserScoresOptions other)
		{
			this.m_ApiVersion = 2;
			this.UserIds = other.UserIds;
			this.StatInfo = other.StatInfo;
			this.StartTime = other.StartTime;
			this.EndTime = other.EndTime;
			this.LocalUserId = other.LocalUserId;
		}

		public void Set(ref QueryLeaderboardUserScoresOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.UserIds = other.Value.UserIds;
				this.StatInfo = other.Value.StatInfo;
				this.StartTime = other.Value.StartTime;
				this.EndTime = other.Value.EndTime;
				this.LocalUserId = other.Value.LocalUserId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_UserIds);
			Helper.Dispose(ref this.m_StatInfo);
			Helper.Dispose(ref this.m_LocalUserId);
		}
	}
}
