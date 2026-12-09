using System;

namespace Epic.OnlineServices.Achievements
{
	public struct CopyPlayerAchievementByAchievementIdOptions
	{
		public ProductUserId TargetUserId { readonly get; set; }

		public Utf8String AchievementId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }
	}
}
