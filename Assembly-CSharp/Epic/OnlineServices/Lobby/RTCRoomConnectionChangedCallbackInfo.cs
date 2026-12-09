using System;

namespace Epic.OnlineServices.Lobby
{
	public struct RTCRoomConnectionChangedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public Utf8String LobbyId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public bool IsConnected { readonly get; set; }

		public Result DisconnectReason { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref RTCRoomConnectionChangedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LobbyId = other.LobbyId;
			this.LocalUserId = other.LocalUserId;
			this.IsConnected = other.IsConnected;
			this.DisconnectReason = other.DisconnectReason;
		}
	}
}
