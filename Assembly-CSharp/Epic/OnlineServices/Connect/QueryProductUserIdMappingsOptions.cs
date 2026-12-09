using System;

namespace Epic.OnlineServices.Connect
{
	public struct QueryProductUserIdMappingsOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		internal ExternalAccountType AccountIdType_DEPRECATED { readonly get; set; }

		public ProductUserId[] ProductUserIds { readonly get; set; }
	}
}
