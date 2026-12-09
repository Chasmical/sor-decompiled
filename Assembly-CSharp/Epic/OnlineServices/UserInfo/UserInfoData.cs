using System;

namespace Epic.OnlineServices.UserInfo
{
	public struct UserInfoData
	{
		public EpicAccountId UserId { readonly get; set; }

		public Utf8String Country { readonly get; set; }

		public Utf8String DisplayName { readonly get; set; }

		public Utf8String PreferredLanguage { readonly get; set; }

		public Utf8String Nickname { readonly get; set; }

		public Utf8String DisplayNameSanitized { readonly get; set; }

		internal void Set(ref UserInfoDataInternal other)
		{
			this.UserId = other.UserId;
			this.Country = other.Country;
			this.DisplayName = other.DisplayName;
			this.PreferredLanguage = other.PreferredLanguage;
			this.Nickname = other.Nickname;
			this.DisplayNameSanitized = other.DisplayNameSanitized;
		}
	}
}
