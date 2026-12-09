using System;

namespace Epic.OnlineServices.Connect
{
	public struct CopyProductUserExternalAccountByAccountTypeOptions
	{
		public ProductUserId TargetUserId { readonly get; set; }

		public ExternalAccountType AccountIdType { readonly get; set; }
	}
}
