using System;

namespace Epic.OnlineServices.Sessions
{
	public struct LeaveSessionRequestedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String SessionName { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref LeaveSessionRequestedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.SessionName = other.SessionName;
		}
	}
}
