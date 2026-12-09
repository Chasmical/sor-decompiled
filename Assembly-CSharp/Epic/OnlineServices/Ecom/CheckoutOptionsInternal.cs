using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CheckoutOptionsInternal : ISettable<CheckoutOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_OverrideCatalogNamespace;

		private uint m_EntryCount;

		private IntPtr m_Entries;

		private CheckoutOrientation m_PreferredOrientation;

		public EpicAccountId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public Utf8String OverrideCatalogNamespace
		{
			set
			{
				Helper.Set(value, ref this.m_OverrideCatalogNamespace);
			}
		}

		public CheckoutEntry[] Entries
		{
			set
			{
				Helper.Set<CheckoutEntry, CheckoutEntryInternal>(ref value, ref this.m_Entries, out this.m_EntryCount);
			}
		}

		public CheckoutOrientation PreferredOrientation
		{
			set
			{
				this.m_PreferredOrientation = value;
			}
		}

		public void Set(ref CheckoutOptions other)
		{
			this.m_ApiVersion = 2;
			this.LocalUserId = other.LocalUserId;
			this.OverrideCatalogNamespace = other.OverrideCatalogNamespace;
			this.Entries = other.Entries;
			this.PreferredOrientation = other.PreferredOrientation;
		}

		public void Set(ref CheckoutOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.LocalUserId = other.Value.LocalUserId;
				this.OverrideCatalogNamespace = other.Value.OverrideCatalogNamespace;
				this.Entries = other.Value.Entries;
				this.PreferredOrientation = other.Value.PreferredOrientation;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_OverrideCatalogNamespace);
			Helper.Dispose(ref this.m_Entries);
		}
	}
}
