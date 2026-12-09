using System;

namespace Epic.OnlineServices.Leaderboards
{
	public struct LeaderboardRecord
	{
		public ProductUserId UserId { readonly get; set; }

		public uint Rank { readonly get; set; }

		public int Score { readonly get; set; }

		public Utf8String UserDisplayName { readonly get; set; }

		internal void Set(ref LeaderboardRecordInternal other)
		{
			this.UserId = other.UserId;
			this.Rank = other.Rank;
			this.Score = other.Score;
			this.UserDisplayName = other.UserDisplayName;
		}
	}
}
