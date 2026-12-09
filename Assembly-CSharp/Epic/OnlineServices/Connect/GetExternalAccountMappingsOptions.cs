using System;

namespace Epic.OnlineServices.Connect
{
	public struct GetExternalAccountMappingsOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public ExternalAccountType AccountIdType { readonly get; set; }

		public Utf8String TargetExternalUserId { readonly get; set; }
	}
}
