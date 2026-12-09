using System;

namespace Epic.OnlineServices.Achievements
{
	public struct Definition
	{
		public Utf8String AchievementId { readonly get; set; }

		public Utf8String DisplayName { readonly get; set; }

		public Utf8String Description { readonly get; set; }

		public Utf8String LockedDisplayName { readonly get; set; }

		public Utf8String LockedDescription { readonly get; set; }

		public Utf8String HiddenDescription { readonly get; set; }

		public Utf8String CompletionDescription { readonly get; set; }

		public Utf8String UnlockedIconId { readonly get; set; }

		public Utf8String LockedIconId { readonly get; set; }

		public bool IsHidden { readonly get; set; }

		public StatThresholds[] StatThresholds { readonly get; set; }

		internal void Set(ref DefinitionInternal other)
		{
			this.AchievementId = other.AchievementId;
			this.DisplayName = other.DisplayName;
			this.Description = other.Description;
			this.LockedDisplayName = other.LockedDisplayName;
			this.LockedDescription = other.LockedDescription;
			this.HiddenDescription = other.HiddenDescription;
			this.CompletionDescription = other.CompletionDescription;
			this.UnlockedIconId = other.UnlockedIconId;
			this.LockedIconId = other.LockedIconId;
			this.IsHidden = other.IsHidden;
			this.StatThresholds = other.StatThresholds;
		}
	}
}
