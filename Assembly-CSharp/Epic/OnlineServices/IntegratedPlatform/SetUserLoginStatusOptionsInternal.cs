using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.IntegratedPlatform
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SetUserLoginStatusOptionsInternal : ISettable<SetUserLoginStatusOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PlatformType;

		private IntPtr m_LocalPlatformUserId;

		private LoginStatus m_CurrentLoginStatus;

		public Utf8String PlatformType
		{
			set
			{
				Helper.Set(value, ref this.m_PlatformType);
			}
		}

		public Utf8String LocalPlatformUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalPlatformUserId);
			}
		}

		public LoginStatus CurrentLoginStatus
		{
			set
			{
				this.m_CurrentLoginStatus = value;
			}
		}

		public void Set(ref SetUserLoginStatusOptions other)
		{
			this.m_ApiVersion = 1;
			this.PlatformType = other.PlatformType;
			this.LocalPlatformUserId = other.LocalPlatformUserId;
			this.CurrentLoginStatus = other.CurrentLoginStatus;
		}

		public void Set(ref SetUserLoginStatusOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.PlatformType = other.Value.PlatformType;
				this.LocalPlatformUserId = other.Value.LocalPlatformUserId;
				this.CurrentLoginStatus = other.Value.CurrentLoginStatus;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_PlatformType);
			Helper.Dispose(ref this.m_LocalPlatformUserId);
		}
	}
}
