using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Connect
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CredentialsInternal : IGettable<Credentials>, ISettable<Credentials>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Token;

		private ExternalCredentialType m_Type;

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

		public ExternalCredentialType Type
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

		public void Set(ref Credentials other)
		{
			this.m_ApiVersion = 1;
			this.Token = other.Token;
			this.Type = other.Type;
		}

		public void Set(ref Credentials? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Token = other.Value.Token;
				this.Type = other.Value.Type;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Token);
		}

		public void Get(out Credentials output)
		{
			output = default(Credentials);
			output.Set(ref this);
		}
	}
}
