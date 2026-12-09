using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CatalogItem
	{
		public Utf8String CatalogNamespace { readonly get; set; }

		public Utf8String Id { readonly get; set; }

		public Utf8String EntitlementName { readonly get; set; }

		public Utf8String TitleText { readonly get; set; }

		public Utf8String DescriptionText { readonly get; set; }

		public Utf8String LongDescriptionText { readonly get; set; }

		public Utf8String TechnicalDetailsText { readonly get; set; }

		public Utf8String DeveloperText { readonly get; set; }

		public EcomItemType ItemType { readonly get; set; }

		public long EntitlementEndTimestamp { readonly get; set; }

		internal void Set(ref CatalogItemInternal other)
		{
			this.CatalogNamespace = other.CatalogNamespace;
			this.Id = other.Id;
			this.EntitlementName = other.EntitlementName;
			this.TitleText = other.TitleText;
			this.DescriptionText = other.DescriptionText;
			this.LongDescriptionText = other.LongDescriptionText;
			this.TechnicalDetailsText = other.TechnicalDetailsText;
			this.DeveloperText = other.DeveloperText;
			this.ItemType = other.ItemType;
			this.EntitlementEndTimestamp = other.EntitlementEndTimestamp;
		}
	}
}
