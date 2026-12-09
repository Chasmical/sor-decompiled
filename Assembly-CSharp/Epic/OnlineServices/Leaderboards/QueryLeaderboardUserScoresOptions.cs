using System;

namespace Epic.OnlineServices.Leaderboards
{
	public struct QueryLeaderboardUserScoresOptions
	{
		public ProductUserId[] UserIds { readonly get; set; }

		public UserScoresQueryStatInfo[] StatInfo { readonly get; set; }

		public DateTimeOffset? StartTime { readonly get; set; }

		public DateTimeOffset? EndTime { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }
	}
}
