using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyEntitlementByNameAndIndexOptionsInternal : ISettable<CopyEntitlementByNameAndIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_EntitlementName;

		private uint m_Index;

		public EpicAccountId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public Utf8String EntitlementName
		{
			set
			{
				Helper.Set(value, ref this.m_EntitlementName);
			}
		}

		public uint Index
		{
			set
			{
				this.m_Index = value;
			}
		}

		public void Set(ref CopyEntitlementByNameAndIndexOptions other)
		{
			this.m_ApiVersion = 1;
			this.LocalUserId = other.LocalUserId;
			this.EntitlementName = other.EntitlementName;
			this.Index = other.Index;
		}

		public void Set(ref CopyEntitlementByNameAndIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.LocalUserId = other.Value.LocalUserId;
				this.EntitlementName = other.Value.EntitlementName;
				this.Index = other.Value.Index;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_EntitlementName);
		}
	}
}
