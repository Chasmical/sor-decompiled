using System;

namespace Epic.OnlineServices.Friends
{
	public struct AcceptInviteOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }
	}
}
