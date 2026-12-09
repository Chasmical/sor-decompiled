using System;

namespace Epic.OnlineServices.Ecom
{
	public struct Entitlement
	{
		public Utf8String EntitlementName { readonly get; set; }

		public Utf8String EntitlementId { readonly get; set; }

		public Utf8String CatalogItemId { readonly get; set; }

		public int ServerIndex { readonly get; set; }

		public bool Redeemed { readonly get; set; }

		public long EndTimestamp { readonly get; set; }

		internal void Set(ref EntitlementInternal other)
		{
			this.EntitlementName = other.EntitlementName;
			this.EntitlementId = other.EntitlementId;
			this.CatalogItemId = other.CatalogItemId;
			this.ServerIndex = other.ServerIndex;
			this.Redeemed = other.Redeemed;
			this.EndTimestamp = other.EndTimestamp;
		}
	}
}
