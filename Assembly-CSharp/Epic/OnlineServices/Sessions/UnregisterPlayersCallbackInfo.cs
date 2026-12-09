using System;

namespace Epic.OnlineServices.Sessions
{
	public struct UnregisterPlayersCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public ProductUserId[] UnregisteredPlayers { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref UnregisterPlayersCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.UnregisteredPlayers = other.UnregisteredPlayers;
		}
	}
}
