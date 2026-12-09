using System;

namespace Epic.OnlineServices.Achievements
{
	public struct QueryPlayerAchievementsOptions
	{
		public ProductUserId TargetUserId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }
	}
}
