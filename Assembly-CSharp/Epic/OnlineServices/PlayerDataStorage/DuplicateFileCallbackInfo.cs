using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct DuplicateFileCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref DuplicateFileCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
		}
	}
}
