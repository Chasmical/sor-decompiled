using System;

namespace Epic.OnlineServices.UserInfo
{
	public struct BestDisplayName
	{
		public EpicAccountId UserId { readonly get; set; }

		public Utf8String DisplayName { readonly get; set; }

		public Utf8String DisplayNameSanitized { readonly get; set; }

		public Utf8String Nickname { readonly get; set; }

		public uint PlatformType { readonly get; set; }

		internal void Set(ref BestDisplayNameInternal other)
		{
			this.UserId = other.UserId;
			this.DisplayName = other.DisplayName;
			this.DisplayNameSanitized = other.DisplayNameSanitized;
			this.Nickname = other.Nickname;
			this.PlatformType = other.PlatformType;
		}
	}
}
