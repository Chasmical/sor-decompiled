using System;

namespace Epic.OnlineServices.Stats
{
	public struct QueryStatsOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public DateTimeOffset? StartTime { readonly get; set; }

		public DateTimeOffset? EndTime { readonly get; set; }

		public Utf8String[] StatNames { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }
	}
}
