using System;

namespace Epic.OnlineServices.Leaderboards
{
	public struct QueryLeaderboardRanksOptions
	{
		public Utf8String LeaderboardId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }
	}
}
