using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SessionModificationSetAllowedPlatformIdsOptionsInternal : ISettable<SessionModificationSetAllowedPlatformIdsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AllowedPlatformIds;

		private uint m_AllowedPlatformIdsCount;

		public uint[] AllowedPlatformIds
		{
			set
			{
				Helper.Set<uint>(value, ref this.m_AllowedPlatformIds, out this.m_AllowedPlatformIdsCount);
			}
		}

		public void Set(ref SessionModificationSetAllowedPlatformIdsOptions other)
		{
			this.m_ApiVersion = 1;
			this.AllowedPlatformIds = other.AllowedPlatformIds;
		}

		public void Set(ref SessionModificationSetAllowedPlatformIdsOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.AllowedPlatformIds = other.Value.AllowedPlatformIds;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_AllowedPlatformIds);
		}
	}
}
