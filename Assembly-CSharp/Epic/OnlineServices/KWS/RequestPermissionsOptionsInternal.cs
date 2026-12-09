using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.KWS
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct RequestPermissionsOptionsInternal : ISettable<RequestPermissionsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private uint m_PermissionKeyCount;

		private IntPtr m_PermissionKeys;

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public Utf8String[] PermissionKeys
		{
			set
			{
				Helper.Set<Utf8String>(value, ref this.m_PermissionKeys, true, out this.m_PermissionKeyCount);
			}
		}

		public void Set(ref RequestPermissionsOptions other)
		{
			this.m_ApiVersion = 1;
			this.LocalUserId = other.LocalUserId;
			this.PermissionKeys = other.PermissionKeys;
		}

		public void Set(ref RequestPermissionsOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.LocalUserId = other.Value.LocalUserId;
				this.PermissionKeys = other.Value.PermissionKeys;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_PermissionKeys);
		}
	}
}
