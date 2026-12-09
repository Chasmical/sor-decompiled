using System;

namespace Epic.OnlineServices.Lobby
{
	public struct JoinLobbyOptions
	{
		public LobbyDetails LobbyDetailsHandle { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public bool PresenceEnabled { readonly get; set; }

		public LocalRTCOptions? LocalRTCOptions { readonly get; set; }

		public bool CrossplayOptOut { readonly get; set; }

		public LobbyRTCRoomJoinActionType RTCRoomJoinActionType { readonly get; set; }
	}
}
