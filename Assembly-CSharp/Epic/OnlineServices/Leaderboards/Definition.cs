using System;

namespace Epic.OnlineServices.Leaderboards
{
	public struct Definition
	{
		public Utf8String LeaderboardId { readonly get; set; }

		public Utf8String StatName { readonly get; set; }

		public LeaderboardAggregation Aggregation { readonly get; set; }

		public DateTimeOffset? StartTime { readonly get; set; }

		public DateTimeOffset? EndTime { readonly get; set; }

		internal void Set(ref DefinitionInternal other)
		{
			this.LeaderboardId = other.LeaderboardId;
			this.StatName = other.StatName;
			this.Aggregation = other.Aggregation;
			this.StartTime = other.StartTime;
			this.EndTime = other.EndTime;
		}
	}
}
