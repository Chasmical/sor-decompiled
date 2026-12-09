using System;

namespace Epic.OnlineServices.Connect
{
	public struct ExternalAccountInfo
	{
		public ProductUserId ProductUserId { readonly get; set; }

		public Utf8String DisplayName { readonly get; set; }

		public Utf8String AccountId { readonly get; set; }

		public ExternalAccountType AccountIdType { readonly get; set; }

		public DateTimeOffset? LastLoginTime { readonly get; set; }

		internal void Set(ref ExternalAccountInfoInternal other)
		{
			this.ProductUserId = other.ProductUserId;
			this.DisplayName = other.DisplayName;
			this.AccountId = other.AccountId;
			this.AccountIdType = other.AccountIdType;
			this.LastLoginTime = other.LastLoginTime;
		}
	}
}
