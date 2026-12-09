using System;

namespace Epic.OnlineServices.Lobby
{
	public struct LeaveLobbyRequestedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String LobbyId { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref LeaveLobbyRequestedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.LobbyId = other.LobbyId;
		}
	}
}
