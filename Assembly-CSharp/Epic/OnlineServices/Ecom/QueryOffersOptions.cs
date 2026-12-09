using System;

namespace Epic.OnlineServices.Ecom
{
	public struct QueryOffersOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String OverrideCatalogNamespace { readonly get; set; }
	}
}
