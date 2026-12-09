using System;

namespace Epic.OnlineServices.Friends
{
	public struct GetBlockedUserAtIndexOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public int Index { readonly get; set; }
	}
}
