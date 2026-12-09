using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct TransactionCopyEntitlementByIndexOptionsInternal : ISettable<TransactionCopyEntitlementByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_EntitlementIndex;

		public uint EntitlementIndex
		{
			set
			{
				this.m_EntitlementIndex = value;
			}
		}

		public void Set(ref TransactionCopyEntitlementByIndexOptions other)
		{
			this.m_ApiVersion = 1;
			this.EntitlementIndex = other.EntitlementIndex;
		}

		public void Set(ref TransactionCopyEntitlementByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.EntitlementIndex = other.Value.EntitlementIndex;
			}
		}

		public void Dispose()
		{
		}
	}
}
