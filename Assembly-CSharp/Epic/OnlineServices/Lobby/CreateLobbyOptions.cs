using System;

namespace Epic.OnlineServices.Lobby
{
	public struct CreateLobbyOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public uint MaxLobbyMembers { readonly get; set; }

		public LobbyPermissionLevel PermissionLevel { readonly get; set; }

		public bool PresenceEnabled { readonly get; set; }

		public bool AllowInvites { readonly get; set; }

		public Utf8String BucketId { readonly get; set; }

		public bool DisableHostMigration { readonly get; set; }

		public bool EnableRTCRoom { readonly get; set; }

		public LocalRTCOptions? LocalRTCOptions { readonly get; set; }

		public Utf8String LobbyId { readonly get; set; }

		public bool EnableJoinById { readonly get; set; }

		public bool RejoinAfterKickRequiresInvite { readonly get; set; }

		public uint[] AllowedPlatformIds { readonly get; set; }

		public bool CrossplayOptOut { readonly get; set; }

		public LobbyRTCRoomJoinActionType RTCRoomJoinActionType { readonly get; set; }
	}
}
