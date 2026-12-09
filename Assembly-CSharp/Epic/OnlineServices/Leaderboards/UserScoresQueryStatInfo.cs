using System;

namespace Epic.OnlineServices.Leaderboards
{
	public struct UserScoresQueryStatInfo
	{
		public Utf8String StatName { readonly get; set; }

		public LeaderboardAggregation Aggregation { readonly get; set; }

		internal void Set(ref UserScoresQueryStatInfoInternal other)
		{
			this.StatName = other.StatName;
			this.Aggregation = other.Aggregation;
		}
	}
}
