using System;

namespace Epic.OnlineServices.Achievements
{
	public struct CopyUnlockedAchievementByIndexOptions
	{
		public ProductUserId UserId { readonly get; set; }

		public uint AchievementIndex { readonly get; set; }
	}
}
