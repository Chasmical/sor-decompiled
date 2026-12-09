using System;

namespace Epic.OnlineServices.IntegratedPlatform
{
	public struct FinalizeDeferredUserLogoutOptions
	{
		public Utf8String PlatformType { readonly get; set; }

		public Utf8String LocalPlatformUserId { readonly get; set; }

		public LoginStatus ExpectedLoginStatus { readonly get; set; }
	}
}
