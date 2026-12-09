using System;

namespace Epic.OnlineServices.Lobby
{
	public struct CopyLobbyDetailsHandleOptions
	{
		public Utf8String LobbyId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }
	}
}
