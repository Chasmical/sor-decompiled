using System;

namespace Epic.OnlineServices.Friends
{
	public struct OnBlockedUsersUpdateInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }

		public bool Blocked { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref OnBlockedUsersUpdateInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.TargetUserId = other.TargetUserId;
			this.Blocked = other.Blocked;
		}
	}
}
