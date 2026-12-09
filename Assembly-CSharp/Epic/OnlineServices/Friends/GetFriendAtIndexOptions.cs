using System;

namespace Epic.OnlineServices.Friends
{
	public struct GetFriendAtIndexOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public int Index { readonly get; set; }
	}
}
