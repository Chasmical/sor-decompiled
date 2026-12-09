using System;

namespace Epic.OnlineServices.Friends
{
	public struct GetStatusOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }
	}
}
