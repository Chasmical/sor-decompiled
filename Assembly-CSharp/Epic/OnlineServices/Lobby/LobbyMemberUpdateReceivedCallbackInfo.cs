using System;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyMemberUpdateReceivedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public Utf8String LobbyId { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref LobbyMemberUpdateReceivedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LobbyId = other.LobbyId;
			this.TargetUserId = other.TargetUserId;
		}
	}
}
