using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QueryEntitlementsOptionsInternal : ISettable<QueryEntitlementsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_EntitlementNames;

		private uint m_EntitlementNameCount;

		private int m_IncludeRedeemed;

		private IntPtr m_OverrideCatalogNamespace;

		public EpicAccountId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public Utf8String[] EntitlementNames
		{
			set
			{
				Helper.Set<Utf8String>(value, ref this.m_EntitlementNames, out this.m_EntitlementNameCount);
			}
		}

		public bool IncludeRedeemed
		{
			set
			{
				Helper.Set(value, ref this.m_IncludeRedeemed);
			}
		}

		public Utf8String OverrideCatalogNamespace
		{
			set
			{
				Helper.Set(value, ref this.m_OverrideCatalogNamespace);
			}
		}

		public void Set(ref QueryEntitlementsOptions other)
		{
			this.m_ApiVersion = 3;
			this.LocalUserId = other.LocalUserId;
			this.EntitlementNames = other.EntitlementNames;
			this.IncludeRedeemed = other.IncludeRedeemed;
			this.OverrideCatalogNamespace = other.OverrideCatalogNamespace;
		}

		public void Set(ref QueryEntitlementsOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.LocalUserId = other.Value.LocalUserId;
				this.EntitlementNames = other.Value.EntitlementNames;
				this.IncludeRedeemed = other.Value.IncludeRedeemed;
				this.OverrideCatalogNamespace = other.Value.OverrideCatalogNamespace;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_EntitlementNames);
			Helper.Dispose(ref this.m_OverrideCatalogNamespace);
		}
	}
}
