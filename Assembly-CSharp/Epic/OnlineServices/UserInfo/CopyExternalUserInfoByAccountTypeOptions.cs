using System;

namespace Epic.OnlineServices.UserInfo
{
	public struct CopyExternalUserInfoByAccountTypeOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public EpicAccountId TargetUserId { readonly get; set; }

		public ExternalAccountType AccountType { readonly get; set; }
	}
}
