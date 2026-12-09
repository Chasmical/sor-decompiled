using System;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionDetailsSettings
	{
		public Utf8String BucketId { readonly get; set; }

		public uint NumPublicConnections { readonly get; set; }

		public bool AllowJoinInProgress { readonly get; set; }

		public OnlineSessionPermissionLevel PermissionLevel { readonly get; set; }

		public bool InvitesAllowed { readonly get; set; }

		public bool SanctionsEnabled { readonly get; set; }

		public uint[] AllowedPlatformIds { readonly get; set; }

		internal void Set(ref SessionDetailsSettingsInternal other)
		{
			this.BucketId = other.BucketId;
			this.NumPublicConnections = other.NumPublicConnections;
			this.AllowJoinInProgress = other.AllowJoinInProgress;
			this.PermissionLevel = other.PermissionLevel;
			this.InvitesAllowed = other.InvitesAllowed;
			this.SanctionsEnabled = other.SanctionsEnabled;
			this.AllowedPlatformIds = other.AllowedPlatformIds;
		}
	}
}
