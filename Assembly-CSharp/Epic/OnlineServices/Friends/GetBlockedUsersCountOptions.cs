using System;

namespace Epic.OnlineServices.Friends
{
	public struct GetBlockedUsersCountOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }
	}
}
