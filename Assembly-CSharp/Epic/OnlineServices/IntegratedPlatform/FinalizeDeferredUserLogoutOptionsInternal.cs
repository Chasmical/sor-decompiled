using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.IntegratedPlatform
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct FinalizeDeferredUserLogoutOptionsInternal : ISettable<FinalizeDeferredUserLogoutOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PlatformType;

		private IntPtr m_LocalPlatformUserId;

		private LoginStatus m_ExpectedLoginStatus;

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

		public LoginStatus ExpectedLoginStatus
		{
			set
			{
				this.m_ExpectedLoginStatus = value;
			}
		}

		public void Set(ref FinalizeDeferredUserLogoutOptions other)
		{
			this.m_ApiVersion = 1;
			this.PlatformType = other.PlatformType;
			this.LocalPlatformUserId = other.LocalPlatformUserId;
			this.ExpectedLoginStatus = other.ExpectedLoginStatus;
		}

		public void Set(ref FinalizeDeferredUserLogoutOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.PlatformType = other.Value.PlatformType;
				this.LocalPlatformUserId = other.Value.LocalPlatformUserId;
				this.ExpectedLoginStatus = other.Value.ExpectedLoginStatus;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_PlatformType);
			Helper.Dispose(ref this.m_LocalPlatformUserId);
		}
	}
}
