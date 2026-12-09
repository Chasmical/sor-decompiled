using System;

namespace Epic.OnlineServices.Auth
{
	public struct IOSLoginOptions
	{
		public IOSCredentials? Credentials { readonly get; set; }

		public AuthScopeFlags ScopeFlags { readonly get; set; }

		public LoginFlags LoginFlags { readonly get; set; }
	}
}
