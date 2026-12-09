using System;

namespace Epic.OnlineServices.Achievements
{
	public struct UnlockedAchievement
	{
		public Utf8String AchievementId { readonly get; set; }

		public DateTimeOffset? UnlockTime { readonly get; set; }

		internal void Set(ref UnlockedAchievementInternal other)
		{
			this.AchievementId = other.AchievementId;
			this.UnlockTime = other.UnlockTime;
		}
	}
}
