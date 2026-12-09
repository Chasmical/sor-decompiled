using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CheckoutOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String OverrideCatalogNamespace { readonly get; set; }

		public CheckoutEntry[] Entries { readonly get; set; }

		public CheckoutOrientation PreferredOrientation { readonly get; set; }
	}
}
