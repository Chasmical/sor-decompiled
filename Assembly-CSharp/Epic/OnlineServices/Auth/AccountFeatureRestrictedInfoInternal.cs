using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Auth
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct AccountFeatureRestrictedInfoInternal : IGettable<AccountFeatureRestrictedInfo>, ISettable<AccountFeatureRestrictedInfo>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_VerificationURI;

		public Utf8String VerificationURI
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_VerificationURI, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_VerificationURI);
			}
		}

		public void Set(ref AccountFeatureRestrictedInfo other)
		{
			this.m_ApiVersion = 1;
			this.VerificationURI = other.VerificationURI;
		}

		public void Set(ref AccountFeatureRestrictedInfo? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.VerificationURI = other.Value.VerificationURI;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_VerificationURI);
		}

		public void Get(out AccountFeatureRestrictedInfo output)
		{
			output = default(AccountFeatureRestrictedInfo);
			output.Set(ref this);
		}
	}
}
