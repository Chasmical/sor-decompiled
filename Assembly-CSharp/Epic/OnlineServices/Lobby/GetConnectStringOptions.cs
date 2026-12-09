using System;

namespace Epic.OnlineServices.Lobby
{
	public struct GetConnectStringOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String LobbyId { readonly get; set; }
	}
}
