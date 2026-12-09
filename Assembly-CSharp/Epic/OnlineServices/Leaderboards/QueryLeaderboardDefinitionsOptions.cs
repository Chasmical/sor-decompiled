using System;

namespace Epic.OnlineServices.Leaderboards
{
	public struct QueryLeaderboardDefinitionsOptions
	{
		public DateTimeOffset? StartTime { readonly get; set; }

		public DateTimeOffset? EndTime { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }
	}
}
