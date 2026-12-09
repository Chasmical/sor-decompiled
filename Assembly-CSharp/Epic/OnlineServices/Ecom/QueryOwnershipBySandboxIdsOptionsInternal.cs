using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QueryOwnershipBySandboxIdsOptionsInternal : ISettable<QueryOwnershipBySandboxIdsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_SandboxIds;

		private uint m_SandboxIdsCount;

		public EpicAccountId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public Utf8String[] SandboxIds
		{
			set
			{
				Helper.Set<Utf8String>(value, ref this.m_SandboxIds, out this.m_SandboxIdsCount);
			}
		}

		public void Set(ref QueryOwnershipBySandboxIdsOptions other)
		{
			this.m_ApiVersion = 1;
			this.LocalUserId = other.LocalUserId;
			this.SandboxIds = other.SandboxIds;
		}

		public void Set(ref QueryOwnershipBySandboxIdsOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.LocalUserId = other.Value.LocalUserId;
				this.SandboxIds = other.Value.SandboxIds;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_SandboxIds);
		}
	}
}
