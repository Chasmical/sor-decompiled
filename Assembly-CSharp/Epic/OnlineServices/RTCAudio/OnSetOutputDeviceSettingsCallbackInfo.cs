using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct OnSetOutputDeviceSettingsCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public Utf8String RealDeviceId { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref OnSetOutputDeviceSettingsCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.RealDeviceId = other.RealDeviceId;
		}
	}
}
