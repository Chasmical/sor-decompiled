using System;

namespace Epic.OnlineServices.Lobby
{
	public struct AddNotifyRTCRoomConnectionChangedOptions
	{
		internal Utf8String LobbyId_DEPRECATED { readonly get; set; }

		internal ProductUserId LocalUserId_DEPRECATED { readonly get; set; }
	}
}
