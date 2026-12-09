using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QueryOwnershipTokenOptionsInternal : ISettable<QueryOwnershipTokenOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_CatalogItemIds;

		private uint m_CatalogItemIdCount;

		private IntPtr m_CatalogNamespace;

		public EpicAccountId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public Utf8String[] CatalogItemIds
		{
			set
			{
				Helper.Set<Utf8String>(value, ref this.m_CatalogItemIds, out this.m_CatalogItemIdCount);
			}
		}

		public Utf8String CatalogNamespace
		{
			set
			{
				Helper.Set(value, ref this.m_CatalogNamespace);
			}
		}

		public void Set(ref QueryOwnershipTokenOptions other)
		{
			this.m_ApiVersion = 2;
			this.LocalUserId = other.LocalUserId;
			this.CatalogItemIds = other.CatalogItemIds;
			this.CatalogNamespace = other.CatalogNamespace;
		}

		public void Set(ref QueryOwnershipTokenOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.LocalUserId = other.Value.LocalUserId;
				this.CatalogItemIds = other.Value.CatalogItemIds;
				this.CatalogNamespace = other.Value.CatalogNamespace;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_CatalogItemIds);
			Helper.Dispose(ref this.m_CatalogNamespace);
		}
	}
}
