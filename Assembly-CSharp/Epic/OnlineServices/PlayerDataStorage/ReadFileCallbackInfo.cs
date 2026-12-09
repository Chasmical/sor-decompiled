using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct ReadFileCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String Filename { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref ReadFileCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.Filename = other.Filename;
		}
	}
}
