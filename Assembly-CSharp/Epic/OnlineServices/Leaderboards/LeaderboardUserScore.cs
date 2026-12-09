using System;

namespace Epic.OnlineServices.Leaderboards
{
	public struct LeaderboardUserScore
	{
		public ProductUserId UserId { readonly get; set; }

		public int Score { readonly get; set; }

		internal void Set(ref LeaderboardUserScoreInternal other)
		{
			this.UserId = other.UserId;
			this.Score = other.Score;
		}
	}
}
