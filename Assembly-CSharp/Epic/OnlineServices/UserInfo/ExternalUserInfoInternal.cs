using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.UserInfo
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct ExternalUserInfoInternal : IGettable<ExternalUserInfo>, ISettable<ExternalUserInfo>, IDisposable
	{
		private int m_ApiVersion;

		private ExternalAccountType m_AccountType;

		private IntPtr m_AccountId;

		private IntPtr m_DisplayName;

		private IntPtr m_DisplayNameSanitized;

		public ExternalAccountType AccountType
		{
			get
			{
				return this.m_AccountType;
			}
			set
			{
				this.m_AccountType = value;
			}
		}

		public Utf8String AccountId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_AccountId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_AccountId);
			}
		}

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

		public Utf8String DisplayNameSanitized
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_DisplayNameSanitized, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_DisplayNameSanitized);
			}
		}

		public void Set(ref ExternalUserInfo other)
		{
			this.m_ApiVersion = 2;
			this.AccountType = other.AccountType;
			this.AccountId = other.AccountId;
			this.DisplayName = other.DisplayName;
			this.DisplayNameSanitized = other.DisplayNameSanitized;
		}

		public void Set(ref ExternalUserInfo? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.AccountType = other.Value.AccountType;
				this.AccountId = other.Value.AccountId;
				this.DisplayName = other.Value.DisplayName;
				this.DisplayNameSanitized = other.Value.DisplayNameSanitized;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_AccountId);
			Helper.Dispose(ref this.m_DisplayName);
			Helper.Dispose(ref this.m_DisplayNameSanitized);
		}

		public void Get(out ExternalUserInfo output)
		{
			output = default(ExternalUserInfo);
			output.Set(ref this);
		}
	}
}
