using System;

namespace Epic.OnlineServices.Leaderboards
{
	public struct CopyLeaderboardUserScoreByUserIdOptions
	{
		public ProductUserId UserId { readonly get; set; }

		public Utf8String StatName { readonly get; set; }
	}
}
