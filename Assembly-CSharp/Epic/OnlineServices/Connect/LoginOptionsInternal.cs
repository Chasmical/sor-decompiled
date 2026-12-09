using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Connect
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LoginOptionsInternal : ISettable<LoginOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Credentials;

		private IntPtr m_UserLoginInfo;

		public Credentials? Credentials
		{
			set
			{
				Helper.Set<Credentials, CredentialsInternal>(ref value, ref this.m_Credentials);
			}
		}

		public UserLoginInfo? UserLoginInfo
		{
			set
			{
				Helper.Set<UserLoginInfo, UserLoginInfoInternal>(ref value, ref this.m_UserLoginInfo);
			}
		}

		public void Set(ref LoginOptions other)
		{
			this.m_ApiVersion = 2;
			this.Credentials = other.Credentials;
			this.UserLoginInfo = other.UserLoginInfo;
		}

		public void Set(ref LoginOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.Credentials = other.Value.Credentials;
				this.UserLoginInfo = other.Value.UserLoginInfo;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Credentials);
			Helper.Dispose(ref this.m_UserLoginInfo);
		}
	}
}
