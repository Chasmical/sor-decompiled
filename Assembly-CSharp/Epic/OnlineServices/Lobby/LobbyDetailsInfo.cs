using System;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyDetailsInfo
	{
		public Utf8String LobbyId { readonly get; set; }

		public ProductUserId LobbyOwnerUserId { readonly get; set; }

		public LobbyPermissionLevel PermissionLevel { readonly get; set; }

		public uint AvailableSlots { readonly get; set; }

		public uint MaxMembers { readonly get; set; }

		public bool AllowInvites { readonly get; set; }

		public Utf8String BucketId { readonly get; set; }

		public bool AllowHostMigration { readonly get; set; }

		public bool RTCRoomEnabled { readonly get; set; }

		public bool AllowJoinById { readonly get; set; }

		public bool RejoinAfterKickRequiresInvite { readonly get; set; }

		public bool PresenceEnabled { readonly get; set; }

		public uint[] AllowedPlatformIds { readonly get; set; }

		internal void Set(ref LobbyDetailsInfoInternal other)
		{
			this.LobbyId = other.LobbyId;
			this.LobbyOwnerUserId = other.LobbyOwnerUserId;
			this.PermissionLevel = other.PermissionLevel;
			this.AvailableSlots = other.AvailableSlots;
			this.MaxMembers = other.MaxMembers;
			this.AllowInvites = other.AllowInvites;
			this.BucketId = other.BucketId;
			this.AllowHostMigration = other.AllowHostMigration;
			this.RTCRoomEnabled = other.RTCRoomEnabled;
			this.AllowJoinById = other.AllowJoinById;
			this.RejoinAfterKickRequiresInvite = other.RejoinAfterKickRequiresInvite;
			this.PresenceEnabled = other.PresenceEnabled;
			this.AllowedPlatformIds = other.AllowedPlatformIds;
		}
	}
}
