using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Auth
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct PinGrantInfoInternal : IGettable<PinGrantInfo>, ISettable<PinGrantInfo>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserCode;

		private IntPtr m_VerificationURI;

		private int m_ExpiresIn;

		private IntPtr m_VerificationURIComplete;

		public Utf8String UserCode
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_UserCode, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_UserCode);
			}
		}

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

		public int ExpiresIn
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

		public Utf8String VerificationURIComplete
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_VerificationURIComplete, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_VerificationURIComplete);
			}
		}

		public void Set(ref PinGrantInfo other)
		{
			this.m_ApiVersion = 2;
			this.UserCode = other.UserCode;
			this.VerificationURI = other.VerificationURI;
			this.ExpiresIn = other.ExpiresIn;
			this.VerificationURIComplete = other.VerificationURIComplete;
		}

		public void Set(ref PinGrantInfo? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.UserCode = other.Value.UserCode;
				this.VerificationURI = other.Value.VerificationURI;
				this.ExpiresIn = other.Value.ExpiresIn;
				this.VerificationURIComplete = other.Value.VerificationURIComplete;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_UserCode);
			Helper.Dispose(ref this.m_VerificationURI);
			Helper.Dispose(ref this.m_VerificationURIComplete);
		}

		public void Get(out PinGrantInfo output)
		{
			output = default(PinGrantInfo);
			output.Set(ref this);
		}
	}
}
