using System;

namespace Epic.OnlineServices.Achievements
{
	public struct OnUnlockAchievementsCompleteCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public ProductUserId UserId { readonly get; set; }

		public uint AchievementsCount { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref OnUnlockAchievementsCompleteCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.UserId = other.UserId;
			this.AchievementsCount = other.AchievementsCount;
		}
	}
}
