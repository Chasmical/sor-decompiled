using System;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyUpdateReceivedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public Utf8String LobbyId { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref LobbyUpdateReceivedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LobbyId = other.LobbyId;
		}
	}
}
