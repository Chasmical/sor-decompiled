using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct OnUnregisterPlatformUserCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public Utf8String PlatformUserId { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref OnUnregisterPlatformUserCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.PlatformUserId = other.PlatformUserId;
		}
	}
}
