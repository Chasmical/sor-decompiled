using System;

namespace Epic.OnlineServices.Presence
{
	public struct JoinGameAcceptedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public Utf8String JoinInfo { readonly get; set; }

		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }

		public ulong UiEventId { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref JoinGameAcceptedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.JoinInfo = other.JoinInfo;
			this.LocalUserId = other.LocalUserId;
			this.TargetUserId = other.TargetUserId;
			this.UiEventId = other.UiEventId;
		}
	}
}
