using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Auth
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct IOSCredentialsInternal : IGettable<IOSCredentials>, ISettable<IOSCredentials>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Id;

		private IntPtr m_Token;

		private LoginCredentialType m_Type;

		private IntPtr m_SystemAuthCredentialsOptions;

		private ExternalCredentialType m_ExternalType;

		public Utf8String Id
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Id, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Id);
			}
		}

		public Utf8String Token
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Token, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Token);
			}
		}

		public LoginCredentialType Type
		{
			get
			{
				return this.m_Type;
			}
			set
			{
				this.m_Type = value;
			}
		}

		public IOSCredentialsSystemAuthCredentialsOptions? SystemAuthCredentialsOptions
		{
			get
			{
				IOSCredentialsSystemAuthCredentialsOptions? ioscredentialsSystemAuthCredentialsOptions;
				Helper.Get<IOSCredentialsSystemAuthCredentialsOptionsInternal, IOSCredentialsSystemAuthCredentialsOptions>(this.m_SystemAuthCredentialsOptions, out ioscredentialsSystemAuthCredentialsOptions);
				return ioscredentialsSystemAuthCredentialsOptions;
			}
			set
			{
				Helper.Set<IOSCredentialsSystemAuthCredentialsOptions, IOSCredentialsSystemAuthCredentialsOptionsInternal>(ref value, ref this.m_SystemAuthCredentialsOptions);
			}
		}

		public ExternalCredentialType ExternalType
		{
			get
			{
				return this.m_ExternalType;
			}
			set
			{
				this.m_ExternalType = value;
			}
		}

		public void Set(ref IOSCredentials other)
		{
			this.m_ApiVersion = 4;
			this.Id = other.Id;
			this.Token = other.Token;
			this.Type = other.Type;
			this.SystemAuthCredentialsOptions = other.SystemAuthCredentialsOptions;
			this.ExternalType = other.ExternalType;
		}

		public void Set(ref IOSCredentials? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 4;
				this.Id = other.Value.Id;
				this.Token = other.Value.Token;
				this.Type = other.Value.Type;
				this.SystemAuthCredentialsOptions = other.Value.SystemAuthCredentialsOptions;
				this.ExternalType = other.Value.ExternalType;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Id);
			Helper.Dispose(ref this.m_Token);
			Helper.Dispose(ref this.m_SystemAuthCredentialsOptions);
		}

		public void Get(out IOSCredentials output)
		{
			output = default(IOSCredentials);
			output.Set(ref this);
		}
	}
}
