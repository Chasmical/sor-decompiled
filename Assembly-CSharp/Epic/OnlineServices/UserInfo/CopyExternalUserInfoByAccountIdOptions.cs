using System;

namespace Epic.OnlineServices.UserInfo
{
	public struct CopyExternalUserInfoByAccountIdOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }

		public Utf8String AccountId { readonly get; set; }
	}
}
