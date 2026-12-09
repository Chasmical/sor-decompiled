using System;

namespace Epic.OnlineServices.UserInfo
{
	public struct QueryUserInfoByExternalAccountOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String ExternalAccountId { readonly get; set; }

		public ExternalAccountType AccountType { readonly get; set; }
	}
}
