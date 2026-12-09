using System;

namespace Epic.OnlineServices.Sanctions
{
	public struct CreatePlayerSanctionAppealCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public Utf8String ReferenceId { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref CreatePlayerSanctionAppealCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.ReferenceId = other.ReferenceId;
		}
	}
}
