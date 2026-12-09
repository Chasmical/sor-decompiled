using System;

namespace Epic.OnlineServices.Lobby
{
	public struct LeaveRTCRoomOptions
	{
		public Utf8String LobbyId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }
	}
}
