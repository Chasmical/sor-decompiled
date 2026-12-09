using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CatalogOffer
	{
		public int ServerIndex { readonly get; set; }

		public Utf8String CatalogNamespace { readonly get; set; }

		public Utf8String Id { readonly get; set; }

		public Utf8String TitleText { readonly get; set; }

		public Utf8String DescriptionText { readonly get; set; }

		public Utf8String LongDescriptionText { readonly get; set; }

		internal Utf8String TechnicalDetailsText_DEPRECATED { readonly get; set; }

		public Utf8String CurrencyCode { readonly get; set; }

		public Result PriceResult { readonly get; set; }

		internal uint OriginalPrice_DEPRECATED { readonly get; set; }

		internal uint CurrentPrice_DEPRECATED { readonly get; set; }

		public byte DiscountPercentage { readonly get; set; }

		public long ExpirationTimestamp { readonly get; set; }

		internal uint PurchasedCount_DEPRECATED { readonly get; set; }

		public int PurchaseLimit { readonly get; set; }

		public bool AvailableForPurchase { readonly get; set; }

		public ulong OriginalPrice64 { readonly get; set; }

		public ulong CurrentPrice64 { readonly get; set; }

		public uint DecimalPoint { readonly get; set; }

		public long ReleaseDateTimestamp { readonly get; set; }

		public long EffectiveDateTimestamp { readonly get; set; }

		internal void Set(ref CatalogOfferInternal other)
		{
			this.ServerIndex = other.ServerIndex;
			this.CatalogNamespace = other.CatalogNamespace;
			this.Id = other.Id;
			this.TitleText = other.TitleText;
			this.DescriptionText = other.DescriptionText;
			this.LongDescriptionText = other.LongDescriptionText;
			this.TechnicalDetailsText_DEPRECATED = other.TechnicalDetailsText_DEPRECATED;
			this.CurrencyCode = other.CurrencyCode;
			this.PriceResult = other.PriceResult;
			this.OriginalPrice_DEPRECATED = other.OriginalPrice_DEPRECATED;
			this.CurrentPrice_DEPRECATED = other.CurrentPrice_DEPRECATED;
			this.DiscountPercentage = other.DiscountPercentage;
			this.ExpirationTimestamp = other.ExpirationTimestamp;
			this.PurchasedCount_DEPRECATED = other.PurchasedCount_DEPRECATED;
			this.PurchaseLimit = other.PurchaseLimit;
			this.AvailableForPurchase = other.AvailableForPurchase;
			this.OriginalPrice64 = other.OriginalPrice64;
			this.CurrentPrice64 = other.CurrentPrice64;
			this.DecimalPoint = other.DecimalPoint;
			this.ReleaseDateTimestamp = other.ReleaseDateTimestamp;
			this.EffectiveDateTimestamp = other.EffectiveDateTimestamp;
		}
	}
}
