using System;

namespace Epic.OnlineServices.Connect
{
	public struct GetProductUserIdMappingOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public ExternalAccountType AccountIdType { readonly get; set; }

		public ProductUserId TargetProductUserId { readonly get; set; }
	}
}
