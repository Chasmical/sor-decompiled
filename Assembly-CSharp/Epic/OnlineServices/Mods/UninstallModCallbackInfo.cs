using System;

namespace Epic.OnlineServices.Mods
{
	public struct UninstallModCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public EpicAccountId LocalUserId { readonly get; set; }

		public object ClientData { readonly get; set; }

		public ModIdentifier? Mod { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref UninstallModCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.LocalUserId = other.LocalUserId;
			this.ClientData = other.ClientData;
			this.Mod = other.Mod;
		}
	}
}
