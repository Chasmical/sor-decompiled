using System;

namespace Epic.OnlineServices.Achievements
{
	public struct QueryDefinitionsOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		internal EpicAccountId EpicUserId_DEPRECATED { readonly get; set; }

		internal Utf8String[] HiddenAchievementIds_DEPRECATED { readonly get; set; }
	}
}
