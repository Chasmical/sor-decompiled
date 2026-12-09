using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SessionDetailsAttributeInternal : IGettable<SessionDetailsAttribute>, ISettable<SessionDetailsAttribute>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Data;

		private SessionAttributeAdvertisementType m_AdvertisementType;

		public AttributeData? Data
		{
			get
			{
				AttributeData? attributeData;
				Helper.Get<AttributeDataInternal, AttributeData>(this.m_Data, out attributeData);
				return attributeData;
			}
			set
			{
				Helper.Set<AttributeData, AttributeDataInternal>(ref value, ref this.m_Data);
			}
		}

		public SessionAttributeAdvertisementType AdvertisementType
		{
			get
			{
				return this.m_AdvertisementType;
			}
			set
			{
				this.m_AdvertisementType = value;
			}
		}

		public void Set(ref SessionDetailsAttribute other)
		{
			this.m_ApiVersion = 1;
			this.Data = other.Data;
			this.AdvertisementType = other.AdvertisementType;
		}

		public void Set(ref SessionDetailsAttribute? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Data = other.Value.Data;
				this.AdvertisementType = other.Value.AdvertisementType;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Data);
		}

		public void Get(out SessionDetailsAttribute output)
		{
			output = default(SessionDetailsAttribute);
			output.Set(ref this);
		}
	}
}
