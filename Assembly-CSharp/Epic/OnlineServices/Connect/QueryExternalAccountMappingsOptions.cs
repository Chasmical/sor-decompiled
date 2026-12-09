using System;

namespace Epic.OnlineServices.Connect
{
	public struct QueryExternalAccountMappingsOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public ExternalAccountType AccountIdType { readonly get; set; }

		public Utf8String[] ExternalAccountIds { readonly get; set; }
	}
}
