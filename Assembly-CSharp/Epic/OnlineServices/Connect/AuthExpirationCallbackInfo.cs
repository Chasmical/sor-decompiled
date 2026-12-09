using System;

namespace Epic.OnlineServices.Connect
{
	public struct AuthExpirationCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref AuthExpirationCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
		}
	}
}
