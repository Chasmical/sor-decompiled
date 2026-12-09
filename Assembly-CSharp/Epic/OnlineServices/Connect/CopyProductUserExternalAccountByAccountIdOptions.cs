using System;

namespace Epic.OnlineServices.Connect
{
	public struct CopyProductUserExternalAccountByAccountIdOptions
	{
		public ProductUserId TargetUserId { readonly get; set; }

		public Utf8String AccountId { readonly get; set; }
	}
}
