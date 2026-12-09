using System;

namespace Epic.OnlineServices.Connect
{
	public struct UserLoginInfo
	{
		public Utf8String DisplayName { readonly get; set; }

		public Utf8String NsaIdToken { readonly get; set; }

		internal void Set(ref UserLoginInfoInternal other)
		{
			this.DisplayName = other.DisplayName;
			this.NsaIdToken = other.NsaIdToken;
		}
	}
}
