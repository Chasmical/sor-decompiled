using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CatalogOfferInternal : IGettable<CatalogOffer>, ISettable<CatalogOffer>, IDisposable
	{
		private int m_ApiVersion;

		private int m_ServerIndex;

		private IntPtr m_CatalogNamespace;

		private IntPtr m_Id;

		private IntPtr m_TitleText;

		private IntPtr m_DescriptionText;

		private IntPtr m_LongDescriptionText;

		private IntPtr m_TechnicalDetailsText_DEPRECATED;

		private IntPtr m_CurrencyCode;

		private Result m_PriceResult;

		private uint m_OriginalPrice_DEPRECATED;

		private uint m_CurrentPrice_DEPRECATED;

		private byte m_DiscountPercentage;

		private long m_ExpirationTimestamp;

		private uint m_PurchasedCount_DEPRECATED;

		private int m_PurchaseLimit;

		private int m_AvailableForPurchase;

		private ulong m_OriginalPrice64;

		private ulong m_CurrentPrice64;

		private uint m_DecimalPoint;

		private long m_ReleaseDateTimestamp;

		private long m_EffectiveDateTimestamp;

		public int ServerIndex
		{
			get
			{
				return this.m_ServerIndex;
			}
			set
			{
				this.m_ServerIndex = value;
			}
		}

		public Utf8String CatalogNamespace
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_CatalogNamespace, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_CatalogNamespace);
			}
		}

		public Utf8String Id
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Id, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Id);
			}
		}

		public Utf8String TitleText
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_TitleText, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_TitleText);
			}
		}

		public Utf8String DescriptionText
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_DescriptionText, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_DescriptionText);
			}
		}

		public Utf8String LongDescriptionText
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_LongDescriptionText, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_LongDescriptionText);
			}
		}

		public Utf8String TechnicalDetailsText_DEPRECATED
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_TechnicalDetailsText_DEPRECATED, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_TechnicalDetailsText_DEPRECATED);
			}
		}

		public Utf8String CurrencyCode
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_CurrencyCode, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_CurrencyCode);
			}
		}

		public Result PriceResult
		{
			get
			{
				return this.m_PriceResult;
			}
			set
			{
				this.m_PriceResult = value;
			}
		}

		public uint OriginalPrice_DEPRECATED
		{
			get
			{
				return this.m_OriginalPrice_DEPRECATED;
			}
			set
			{
				this.m_OriginalPrice_DEPRECATED = value;
			}
		}

		public uint CurrentPrice_DEPRECATED
		{
			get
			{
				return this.m_CurrentPrice_DEPRECATED;
			}
			set
			{
				this.m_CurrentPrice_DEPRECATED = value;
			}
		}

		public byte DiscountPercentage
		{
			get
			{
				return this.m_DiscountPercentage;
			}
			set
			{
				this.m_DiscountPercentage = value;
			}
		}

		public long ExpirationTimestamp
		{
			get
			{
				return this.m_ExpirationTimestamp;
			}
			set
			{
				this.m_ExpirationTimestamp = value;
			}
		}

		public uint PurchasedCount_DEPRECATED
		{
			get
			{
				return this.m_PurchasedCount_DEPRECATED;
			}
			set
			{
				this.m_PurchasedCount_DEPRECATED = value;
			}
		}

		public int PurchaseLimit
		{
			get
			{
				return this.m_PurchaseLimit;
			}
			set
			{
				this.m_PurchaseLimit = value;
			}
		}

		public bool AvailableForPurchase
		{
			get
			{
				bool flag;
				Helper.Get(this.m_AvailableForPurchase, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_AvailableForPurchase);
			}
		}

		public ulong OriginalPrice64
		{
			get
			{
				return this.m_OriginalPrice64;
			}
			set
			{
				this.m_OriginalPrice64 = value;
			}
		}

		public ulong CurrentPrice64
		{
			get
			{
				return this.m_CurrentPrice64;
			}
			set
			{
				this.m_CurrentPrice64 = value;
			}
		}

		public uint DecimalPoint
		{
			get
			{
				return this.m_DecimalPoint;
			}
			set
			{
				this.m_DecimalPoint = value;
			}
		}

		public long ReleaseDateTimestamp
		{
			get
			{
				return this.m_ReleaseDateTimestamp;
			}
			set
			{
				this.m_ReleaseDateTimestamp = value;
			}
		}

		public long EffectiveDateTimestamp
		{
			get
			{
				return this.m_EffectiveDateTimestamp;
			}
			set
			{
				this.m_EffectiveDateTimestamp = value;
			}
		}

		public void Set(ref CatalogOffer other)
		{
			this.m_ApiVersion = 5;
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

		public void Set(ref CatalogOffer? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 5;
				this.ServerIndex = other.Value.ServerIndex;
				this.CatalogNamespace = other.Value.CatalogNamespace;
				this.Id = other.Value.Id;
				this.TitleText = other.Value.TitleText;
				this.DescriptionText = other.Value.DescriptionText;
				this.LongDescriptionText = other.Value.LongDescriptionText;
				this.TechnicalDetailsText_DEPRECATED = other.Value.TechnicalDetailsText_DEPRECATED;
				this.CurrencyCode = other.Value.CurrencyCode;
				this.PriceResult = other.Value.PriceResult;
				this.OriginalPrice_DEPRECATED = other.Value.OriginalPrice_DEPRECATED;
				this.CurrentPrice_DEPRECATED = other.Value.CurrentPrice_DEPRECATED;
				this.DiscountPercentage = other.Value.DiscountPercentage;
				this.ExpirationTimestamp = other.Value.ExpirationTimestamp;
				this.PurchasedCount_DEPRECATED = other.Value.PurchasedCount_DEPRECATED;
				this.PurchaseLimit = other.Value.PurchaseLimit;
				this.AvailableForPurchase = other.Value.AvailableForPurchase;
				this.OriginalPrice64 = other.Value.OriginalPrice64;
				this.CurrentPrice64 = other.Value.CurrentPrice64;
				this.DecimalPoint = other.Value.DecimalPoint;
				this.ReleaseDateTimestamp = other.Value.ReleaseDateTimestamp;
				this.EffectiveDateTimestamp = other.Value.EffectiveDateTimestamp;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_CatalogNamespace);
			Helper.Dispose(ref this.m_Id);
			Helper.Dispose(ref this.m_TitleText);
			Helper.Dispose(ref this.m_DescriptionText);
			Helper.Dispose(ref this.m_LongDescriptionText);
			Helper.Dispose(ref this.m_TechnicalDetailsText_DEPRECATED);
			Helper.Dispose(ref this.m_CurrencyCode);
		}

		public void Get(out CatalogOffer output)
		{
			output = default(CatalogOffer);
			output.Set(ref this);
		}
	}
}
