using System;

namespace Epic.OnlineServices.Sessions
{
	public struct RegisterPlayersCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public ProductUserId[] RegisteredPlayers { readonly get; set; }

		public ProductUserId[] SanctionedPlayers { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref RegisterPlayersCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.RegisteredPlayers = other.RegisteredPlayers;
			this.SanctionedPlayers = other.SanctionedPlayers;
		}
	}
}
