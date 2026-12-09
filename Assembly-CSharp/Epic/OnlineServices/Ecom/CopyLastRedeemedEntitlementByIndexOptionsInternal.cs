using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyLastRedeemedEntitlementByIndexOptionsInternal : ISettable<CopyLastRedeemedEntitlementByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private uint m_RedeemedEntitlementIndex;

		public EpicAccountId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public uint RedeemedEntitlementIndex
		{
			set
			{
				this.m_RedeemedEntitlementIndex = value;
			}
		}

		public void Set(ref CopyLastRedeemedEntitlementByIndexOptions other)
		{
			this.m_ApiVersion = 1;
			this.LocalUserId = other.LocalUserId;
			this.RedeemedEntitlementIndex = other.RedeemedEntitlementIndex;
		}

		public void Set(ref CopyLastRedeemedEntitlementByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.LocalUserId = other.Value.LocalUserId;
				this.RedeemedEntitlementIndex = other.Value.RedeemedEntitlementIndex;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
		}
	}
}
