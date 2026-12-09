using System;

namespace Epic.OnlineServices.Achievements
{
	public struct UnlockAchievementsOptions
	{
		public ProductUserId UserId { readonly get; set; }

		public Utf8String[] AchievementIds { readonly get; set; }
	}
}
