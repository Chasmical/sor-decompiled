using System;

namespace Epic.OnlineServices.Auth
{
	public struct LinkAccountCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public EpicAccountId LocalUserId { readonly get; set; }

		public PinGrantInfo? PinGrantInfo { readonly get; set; }

		public EpicAccountId SelectedAccountId { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref LinkAccountCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.PinGrantInfo = other.PinGrantInfo;
			this.SelectedAccountId = other.SelectedAccountId;
		}
	}
}
