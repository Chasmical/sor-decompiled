using System;

namespace Epic.OnlineServices.Achievements
{
	public struct CopyPlayerAchievementByIndexOptions
	{
		public ProductUserId TargetUserId { readonly get; set; }

		public uint AchievementIndex { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }
	}
}
