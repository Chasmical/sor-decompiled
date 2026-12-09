using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Platform
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct ClientCredentialsInternal : IGettable<ClientCredentials>, ISettable<ClientCredentials>, IDisposable
	{
		private IntPtr m_ClientId;

		private IntPtr m_ClientSecret;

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

		public Utf8String ClientSecret
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ClientSecret, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ClientSecret);
			}
		}

		public void Set(ref ClientCredentials other)
		{
			this.ClientId = other.ClientId;
			this.ClientSecret = other.ClientSecret;
		}

		public void Set(ref ClientCredentials? other)
		{
			if (other != null)
			{
				this.ClientId = other.Value.ClientId;
				this.ClientSecret = other.Value.ClientSecret;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientId);
			Helper.Dispose(ref this.m_ClientSecret);
		}

		public void Get(out ClientCredentials output)
		{
			output = default(ClientCredentials);
			output.Set(ref this);
		}
	}
}
