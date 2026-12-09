using System;

namespace Epic.OnlineServices.Sessions
{
	public struct JoinSessionAcceptedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public ulong UiEventId { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref JoinSessionAcceptedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.UiEventId = other.UiEventId;
		}
	}
}
