using System;

namespace Epic.OnlineServices.Achievements
{
	public struct OnAchievementsUnlockedCallbackV2Info : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId UserId { readonly get; set; }

		public Utf8String AchievementId { readonly get; set; }

		public DateTimeOffset? UnlockTime { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref OnAchievementsUnlockedCallbackV2InfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.UserId = other.UserId;
			this.AchievementId = other.AchievementId;
			this.UnlockTime = other.UnlockTime;
		}
	}
}
