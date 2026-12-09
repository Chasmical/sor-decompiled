using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SessionModificationAddAttributeOptionsInternal : ISettable<SessionModificationAddAttributeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionAttribute;

		private SessionAttributeAdvertisementType m_AdvertisementType;

		public AttributeData? SessionAttribute
		{
			set
			{
				Helper.Set<AttributeData, AttributeDataInternal>(ref value, ref this.m_SessionAttribute);
			}
		}

		public SessionAttributeAdvertisementType AdvertisementType
		{
			set
			{
				this.m_AdvertisementType = value;
			}
		}

		public void Set(ref SessionModificationAddAttributeOptions other)
		{
			this.m_ApiVersion = 2;
			this.SessionAttribute = other.SessionAttribute;
			this.AdvertisementType = other.AdvertisementType;
		}

		public void Set(ref SessionModificationAddAttributeOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.SessionAttribute = other.Value.SessionAttribute;
				this.AdvertisementType = other.Value.AdvertisementType;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_SessionAttribute);
		}
	}
}
