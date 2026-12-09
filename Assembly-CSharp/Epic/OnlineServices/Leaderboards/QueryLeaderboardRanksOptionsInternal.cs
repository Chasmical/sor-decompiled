using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Leaderboards
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QueryLeaderboardRanksOptionsInternal : ISettable<QueryLeaderboardRanksOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LeaderboardId;

		private IntPtr m_LocalUserId;

		public Utf8String LeaderboardId
		{
			set
			{
				Helper.Set(value, ref this.m_LeaderboardId);
			}
		}

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public void Set(ref QueryLeaderboardRanksOptions other)
		{
			this.m_ApiVersion = 2;
			this.LeaderboardId = other.LeaderboardId;
			this.LocalUserId = other.LocalUserId;
		}

		public void Set(ref QueryLeaderboardRanksOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.LeaderboardId = other.Value.LeaderboardId;
				this.LocalUserId = other.Value.LocalUserId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LeaderboardId);
			Helper.Dispose(ref this.m_LocalUserId);
		}
	}
}
