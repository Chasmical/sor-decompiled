using System;

namespace Epic.OnlineServices.Friends
{
	public struct SendInviteOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }
	}
}
