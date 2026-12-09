using System;

namespace Epic.OnlineServices.Leaderboards
{
	public struct CopyLeaderboardUserScoreByIndexOptions
	{
		public uint LeaderboardUserScoreIndex { readonly get; set; }

		public Utf8String StatName { readonly get; set; }
	}
}
