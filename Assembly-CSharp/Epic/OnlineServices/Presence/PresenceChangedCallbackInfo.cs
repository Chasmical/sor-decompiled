using System;

namespace Epic.OnlineServices.Presence
{
	public struct PresenceChangedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId PresenceUserId { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref PresenceChangedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.PresenceUserId = other.PresenceUserId;
		}
	}
}
