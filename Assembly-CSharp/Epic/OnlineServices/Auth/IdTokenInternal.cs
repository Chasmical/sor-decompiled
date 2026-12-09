using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Auth
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct IdTokenInternal : IGettable<IdToken>, ISettable<IdToken>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AccountId;

		private IntPtr m_JsonWebToken;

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

		public Utf8String JsonWebToken
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_JsonWebToken, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_JsonWebToken);
			}
		}

		public void Set(ref IdToken other)
		{
			this.m_ApiVersion = 1;
			this.AccountId = other.AccountId;
			this.JsonWebToken = other.JsonWebToken;
		}

		public void Set(ref IdToken? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.AccountId = other.Value.AccountId;
				this.JsonWebToken = other.Value.JsonWebToken;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_AccountId);
			Helper.Dispose(ref this.m_JsonWebToken);
		}

		public void Get(out IdToken output)
		{
			output = default(IdToken);
			output.Set(ref this);
		}
	}
}
