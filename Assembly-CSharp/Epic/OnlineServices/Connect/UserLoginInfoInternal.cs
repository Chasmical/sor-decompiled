using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Connect
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct UserLoginInfoInternal : IGettable<UserLoginInfo>, ISettable<UserLoginInfo>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_DisplayName;

		private IntPtr m_NsaIdToken;

		public Utf8String DisplayName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_DisplayName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_DisplayName);
			}
		}

		public Utf8String NsaIdToken
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_NsaIdToken, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_NsaIdToken);
			}
		}

		public void Set(ref UserLoginInfo other)
		{
			this.m_ApiVersion = 2;
			this.DisplayName = other.DisplayName;
			this.NsaIdToken = other.NsaIdToken;
		}

		public void Set(ref UserLoginInfo? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.DisplayName = other.Value.DisplayName;
				this.NsaIdToken = other.Value.NsaIdToken;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_DisplayName);
			Helper.Dispose(ref this.m_NsaIdToken);
		}

		public void Get(out UserLoginInfo output)
		{
			output = default(UserLoginInfo);
			output.Set(ref this);
		}
	}
}
