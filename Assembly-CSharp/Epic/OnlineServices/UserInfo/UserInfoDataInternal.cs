using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.UserInfo
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct UserInfoDataInternal : IGettable<UserInfoData>, ISettable<UserInfoData>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		private IntPtr m_Country;

		private IntPtr m_DisplayName;

		private IntPtr m_PreferredLanguage;

		private IntPtr m_Nickname;

		private IntPtr m_DisplayNameSanitized;

		public EpicAccountId UserId
		{
			get
			{
				EpicAccountId epicAccountId;
				Helper.Get<EpicAccountId>(this.m_UserId, out epicAccountId);
				return epicAccountId;
			}
			set
			{
				Helper.Set(value, ref this.m_UserId);
			}
		}

		public Utf8String Country
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Country, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Country);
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

		public Utf8String PreferredLanguage
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_PreferredLanguage, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_PreferredLanguage);
			}
		}

		public Utf8String Nickname
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Nickname, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Nickname);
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

		public void Set(ref UserInfoData other)
		{
			this.m_ApiVersion = 3;
			this.UserId = other.UserId;
			this.Country = other.Country;
			this.DisplayName = other.DisplayName;
			this.PreferredLanguage = other.PreferredLanguage;
			this.Nickname = other.Nickname;
			this.DisplayNameSanitized = other.DisplayNameSanitized;
		}

		public void Set(ref UserInfoData? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.UserId = other.Value.UserId;
				this.Country = other.Value.Country;
				this.DisplayName = other.Value.DisplayName;
				this.PreferredLanguage = other.Value.PreferredLanguage;
				this.Nickname = other.Value.Nickname;
				this.DisplayNameSanitized = other.Value.DisplayNameSanitized;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_UserId);
			Helper.Dispose(ref this.m_Country);
			Helper.Dispose(ref this.m_DisplayName);
			Helper.Dispose(ref this.m_PreferredLanguage);
			Helper.Dispose(ref this.m_Nickname);
			Helper.Dispose(ref this.m_DisplayNameSanitized);
		}

		public void Get(out UserInfoData output)
		{
			output = default(UserInfoData);
			output.Set(ref this);
		}
	}
}
