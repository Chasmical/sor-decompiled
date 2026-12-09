using System;

namespace Epic.OnlineServices.Ecom
{
	public struct QueryEntitlementsOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String[] EntitlementNames { readonly get; set; }

		public bool IncludeRedeemed { readonly get; set; }

		public Utf8String OverrideCatalogNamespace { readonly get; set; }
	}
}
