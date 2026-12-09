using System;

namespace Epic.OnlineServices.Achievements
{
	public struct CopyUnlockedAchievementByAchievementIdOptions
	{
		public ProductUserId UserId { readonly get; set; }

		public Utf8String AchievementId { readonly get; set; }
	}
}
