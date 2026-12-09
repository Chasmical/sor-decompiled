using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Auth
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LoginOptionsInternal : ISettable<LoginOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Credentials;

		private AuthScopeFlags m_ScopeFlags;

		private LoginFlags m_LoginFlags;

		public Credentials? Credentials
		{
			set
			{
				Helper.Set<Credentials, CredentialsInternal>(ref value, ref this.m_Credentials);
			}
		}

		public AuthScopeFlags ScopeFlags
		{
			set
			{
				this.m_ScopeFlags = value;
			}
		}

		public LoginFlags LoginFlags
		{
			set
			{
				this.m_LoginFlags = value;
			}
		}

		public void Set(ref LoginOptions other)
		{
			this.m_ApiVersion = 3;
			this.Credentials = other.Credentials;
			this.ScopeFlags = other.ScopeFlags;
			this.LoginFlags = other.LoginFlags;
		}

		public void Set(ref LoginOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.Credentials = other.Value.Credentials;
				this.ScopeFlags = other.Value.ScopeFlags;
				this.LoginFlags = other.Value.LoginFlags;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Credentials);
		}
	}
}
