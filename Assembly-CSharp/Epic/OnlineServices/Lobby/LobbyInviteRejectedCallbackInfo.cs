using System;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyInviteRejectedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public Utf8String InviteId { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }

		public Utf8String LobbyId { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref LobbyInviteRejectedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.InviteId = other.InviteId;
			this.LocalUserId = other.LocalUserId;
			this.TargetUserId = other.TargetUserId;
			this.LobbyId = other.LobbyId;
		}
	}
}
