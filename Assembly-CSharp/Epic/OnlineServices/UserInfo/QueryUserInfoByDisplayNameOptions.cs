using System;

namespace Epic.OnlineServices.UserInfo
{
	public struct QueryUserInfoByDisplayNameOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String DisplayName { readonly get; set; }
	}
}
