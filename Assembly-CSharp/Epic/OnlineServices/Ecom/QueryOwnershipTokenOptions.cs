using System;

namespace Epic.OnlineServices.Ecom
{
	public struct QueryOwnershipTokenOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String[] CatalogItemIds { readonly get; set; }

		public Utf8String CatalogNamespace { readonly get; set; }
	}
}
