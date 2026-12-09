using System;

namespace Epic.OnlineServices.Achievements
{
	public struct OnAchievementsUnlockedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId UserId { readonly get; set; }

		public Utf8String[] AchievementIds { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref OnAchievementsUnlockedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.UserId = other.UserId;
			this.AchievementIds = other.AchievementIds;
		}
	}
}
