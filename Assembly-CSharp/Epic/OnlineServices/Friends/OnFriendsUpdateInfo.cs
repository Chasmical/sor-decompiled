using System;

namespace Epic.OnlineServices.Friends
{
	public struct OnFriendsUpdateInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }

		public FriendsStatus PreviousStatus { readonly get; set; }

		public FriendsStatus CurrentStatus { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref OnFriendsUpdateInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.TargetUserId = other.TargetUserId;
			this.PreviousStatus = other.PreviousStatus;
			this.CurrentStatus = other.CurrentStatus;
		}
	}
}
