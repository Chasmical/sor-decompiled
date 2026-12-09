using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CatalogItemInternal : IGettable<CatalogItem>, ISettable<CatalogItem>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_CatalogNamespace;

		private IntPtr m_Id;

		private IntPtr m_EntitlementName;

		private IntPtr m_TitleText;

		private IntPtr m_DescriptionText;

		private IntPtr m_LongDescriptionText;

		private IntPtr m_TechnicalDetailsText;

		private IntPtr m_DeveloperText;

		private EcomItemType m_ItemType;

		private long m_EntitlementEndTimestamp;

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

		public Utf8String EntitlementName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_EntitlementName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_EntitlementName);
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

		public Utf8String TechnicalDetailsText
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_TechnicalDetailsText, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_TechnicalDetailsText);
			}
		}

		public Utf8String DeveloperText
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_DeveloperText, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_DeveloperText);
			}
		}

		public EcomItemType ItemType
		{
			get
			{
				return this.m_ItemType;
			}
			set
			{
				this.m_ItemType = value;
			}
		}

		public long EntitlementEndTimestamp
		{
			get
			{
				return this.m_EntitlementEndTimestamp;
			}
			set
			{
				this.m_EntitlementEndTimestamp = value;
			}
		}

		public void Set(ref CatalogItem other)
		{
			this.m_ApiVersion = 1;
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

		public void Set(ref CatalogItem? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.CatalogNamespace = other.Value.CatalogNamespace;
				this.Id = other.Value.Id;
				this.EntitlementName = other.Value.EntitlementName;
				this.TitleText = other.Value.TitleText;
				this.DescriptionText = other.Value.DescriptionText;
				this.LongDescriptionText = other.Value.LongDescriptionText;
				this.TechnicalDetailsText = other.Value.TechnicalDetailsText;
				this.DeveloperText = other.Value.DeveloperText;
				this.ItemType = other.Value.ItemType;
				this.EntitlementEndTimestamp = other.Value.EntitlementEndTimestamp;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_CatalogNamespace);
			Helper.Dispose(ref this.m_Id);
			Helper.Dispose(ref this.m_EntitlementName);
			Helper.Dispose(ref this.m_TitleText);
			Helper.Dispose(ref this.m_DescriptionText);
			Helper.Dispose(ref this.m_LongDescriptionText);
			Helper.Dispose(ref this.m_TechnicalDetailsText);
			Helper.Dispose(ref this.m_DeveloperText);
		}

		public void Get(out CatalogItem output)
		{
			output = default(CatalogItem);
			output.Set(ref this);
		}
	}
}
