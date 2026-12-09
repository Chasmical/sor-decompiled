using System;

namespace Epic.OnlineServices.UserInfo
{
	public struct ExternalUserInfo
	{
		public ExternalAccountType AccountType { readonly get; set; }

		public Utf8String AccountId { readonly get; set; }

		public Utf8String DisplayName { readonly get; set; }

		public Utf8String DisplayNameSanitized { readonly get; set; }

		internal void Set(ref ExternalUserInfoInternal other)
		{
			this.AccountType = other.AccountType;
			this.AccountId = other.AccountId;
			this.DisplayName = other.DisplayName;
			this.DisplayNameSanitized = other.DisplayNameSanitized;
		}
	}
}
