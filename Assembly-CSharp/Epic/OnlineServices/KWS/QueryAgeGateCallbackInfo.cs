using System;

namespace Epic.OnlineServices.KWS
{
	public struct QueryAgeGateCallbackInfo : ICallbackInfo
	{
		public Result ResultCode { readonly get; set; }

		public object ClientData { readonly get; set; }

		public Utf8String CountryCode { readonly get; set; }

		public uint AgeOfConsent { readonly get; set; }

		public Result? GetResultCode()
		{
			return new Result?(this.ResultCode);
		}

		internal void Set(ref QueryAgeGateCallbackInfoInternal other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.CountryCode = other.CountryCode;
			this.AgeOfConsent = other.AgeOfConsent;
		}
	}
}
