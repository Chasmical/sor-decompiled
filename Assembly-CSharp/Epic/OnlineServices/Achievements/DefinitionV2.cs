using System;

namespace Epic.OnlineServices.Achievements
{
	public struct DefinitionV2
	{
		public Utf8String AchievementId { readonly get; set; }

		public Utf8String UnlockedDisplayName { readonly get; set; }

		public Utf8String UnlockedDescription { readonly get; set; }

		public Utf8String LockedDisplayName { readonly get; set; }

		public Utf8String LockedDescription { readonly get; set; }

		public Utf8String FlavorText { readonly get; set; }

		public Utf8String UnlockedIconURL { readonly get; set; }

		public Utf8String LockedIconURL { readonly get; set; }

		public bool IsHidden { readonly get; set; }

		public StatThresholds[] StatThresholds { readonly get; set; }

		internal void Set(ref DefinitionV2Internal other)
		{
			this.AchievementId = other.AchievementId;
			this.UnlockedDisplayName = other.UnlockedDisplayName;
			this.UnlockedDescription = other.UnlockedDescription;
			this.LockedDisplayName = other.LockedDisplayName;
			this.LockedDescription = other.LockedDescription;
			this.FlavorText = other.FlavorText;
			this.UnlockedIconURL = other.UnlockedIconURL;
			this.LockedIconURL = other.LockedIconURL;
			this.IsHidden = other.IsHidden;
			this.StatThresholds = other.StatThresholds;
		}
	}
}
