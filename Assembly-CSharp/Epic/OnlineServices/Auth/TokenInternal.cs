using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Auth
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct TokenInternal : IGettable<Token>, ISettable<Token>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_App;

		private IntPtr m_ClientId;

		private IntPtr m_AccountId;

		private IntPtr m_AccessToken;

		private double m_ExpiresIn;

		private IntPtr m_ExpiresAt;

		private AuthTokenType m_AuthType;

		private IntPtr m_RefreshToken;

		private double m_RefreshExpiresIn;

		private IntPtr m_RefreshExpiresAt;

		public Utf8String App
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_App, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_App);
			}
		}

		public Utf8String ClientId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ClientId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ClientId);
			}
		}

		public EpicAccountId AccountId
		{
			get
			{
				EpicAccountId epicAccountId;
				Helper.Get<EpicAccountId>(this.m_AccountId, out epicAccountId);
				return epicAccountId;
			}
			set
			{
				Helper.Set(value, ref this.m_AccountId);
			}
		}

		public Utf8String AccessToken
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_AccessToken, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_AccessToken);
			}
		}

		public double ExpiresIn
		{
			get
			{
				return this.m_ExpiresIn;
			}
			set
			{
				this.m_ExpiresIn = value;
			}
		}

		public Utf8String ExpiresAt
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ExpiresAt, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ExpiresAt);
			}
		}

		public AuthTokenType AuthType
		{
			get
			{
				return this.m_AuthType;
			}
			set
			{
				this.m_AuthType = value;
			}
		}

		public Utf8String RefreshToken
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_RefreshToken, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_RefreshToken);
			}
		}

		public double RefreshExpiresIn
		{
			get
			{
				return this.m_RefreshExpiresIn;
			}
			set
			{
				this.m_RefreshExpiresIn = value;
			}
		}

		public Utf8String RefreshExpiresAt
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_RefreshExpiresAt, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_RefreshExpiresAt);
			}
		}

		public void Set(ref Token other)
		{
			this.m_ApiVersion = 2;
			this.App = other.App;
			this.ClientId = other.ClientId;
			this.AccountId = other.AccountId;
			this.AccessToken = other.AccessToken;
			this.ExpiresIn = other.ExpiresIn;
			this.ExpiresAt = other.ExpiresAt;
			this.AuthType = other.AuthType;
			this.RefreshToken = other.RefreshToken;
			this.RefreshExpiresIn = other.RefreshExpiresIn;
			this.RefreshExpiresAt = other.RefreshExpiresAt;
		}

		public void Set(ref Token? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.App = other.Value.App;
				this.ClientId = other.Value.ClientId;
				this.AccountId = other.Value.AccountId;
				this.AccessToken = other.Value.AccessToken;
				this.ExpiresIn = other.Value.ExpiresIn;
				this.ExpiresAt = other.Value.ExpiresAt;
				this.AuthType = other.Value.AuthType;
				this.RefreshToken = other.Value.RefreshToken;
				this.RefreshExpiresIn = other.Value.RefreshExpiresIn;
				this.RefreshExpiresAt = other.Value.RefreshExpiresAt;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_App);
			Helper.Dispose(ref this.m_ClientId);
			Helper.Dispose(ref this.m_AccountId);
			Helper.Dispose(ref this.m_AccessToken);
			Helper.Dispose(ref this.m_ExpiresAt);
			Helper.Dispose(ref this.m_RefreshToken);
			Helper.Dispose(ref this.m_RefreshExpiresAt);
		}

		public void Get(out Token output)
		{
			output = default(Token);
			output.Set(ref this);
		}
	}
}
