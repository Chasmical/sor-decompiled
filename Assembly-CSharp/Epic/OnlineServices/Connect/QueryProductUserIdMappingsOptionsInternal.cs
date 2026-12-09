using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Connect
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QueryProductUserIdMappingsOptionsInternal : ISettable<QueryProductUserIdMappingsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private ExternalAccountType m_AccountIdType_DEPRECATED;

		private IntPtr m_ProductUserIds;

		private uint m_ProductUserIdCount;

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public ExternalAccountType AccountIdType_DEPRECATED
		{
			set
			{
				this.m_AccountIdType_DEPRECATED = value;
			}
		}

		public ProductUserId[] ProductUserIds
		{
			set
			{
				Helper.Set<ProductUserId>(value, ref this.m_ProductUserIds, out this.m_ProductUserIdCount);
			}
		}

		public void Set(ref QueryProductUserIdMappingsOptions other)
		{
			this.m_ApiVersion = 2;
			this.LocalUserId = other.LocalUserId;
			this.AccountIdType_DEPRECATED = other.AccountIdType_DEPRECATED;
			this.ProductUserIds = other.ProductUserIds;
		}

		public void Set(ref QueryProductUserIdMappingsOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.LocalUserId = other.Value.LocalUserId;
				this.AccountIdType_DEPRECATED = other.Value.AccountIdType_DEPRECATED;
				this.ProductUserIds = other.Value.ProductUserIds;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_ProductUserIds);
		}
	}
}
