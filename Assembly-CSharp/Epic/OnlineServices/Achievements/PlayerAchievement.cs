using System;

namespace Epic.OnlineServices.Achievements
{
	public struct PlayerAchievement
	{
		public Utf8String AchievementId { readonly get; set; }

		public double Progress { readonly get; set; }

		public DateTimeOffset? UnlockTime { readonly get; set; }

		public PlayerStatInfo[] StatInfo { readonly get; set; }

		public Utf8String DisplayName { readonly get; set; }

		public Utf8String Description { readonly get; set; }

		public Utf8String IconURL { readonly get; set; }

		public Utf8String FlavorText { readonly get; set; }

		internal void Set(ref PlayerAchievementInternal other)
		{
			this.AchievementId = other.AchievementId;
			this.Progress = other.Progress;
			this.UnlockTime = other.UnlockTime;
			this.StatInfo = other.StatInfo;
			this.DisplayName = other.DisplayName;
			this.Description = other.Description;
			this.IconURL = other.IconURL;
			this.FlavorText = other.FlavorText;
		}
	}
}
