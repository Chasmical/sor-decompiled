using System;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public struct SetUserLoginStatusOptions
	{
		public Utf8String PlatformType { readonly get; set; }

		public Utf8String LocalPlatformUserId { readonly get; set; }

		public LoginStatus CurrentLoginStatus { readonly get; set; }
	}
}
