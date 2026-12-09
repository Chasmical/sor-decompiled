using System;

namespace Epic.OnlineServices.Lobby
{
	public struct JoinRTCRoomOptions
	{
		public Utf8String LobbyId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public LocalRTCOptions? LocalRTCOptions { readonly get; set; }
	}
}
