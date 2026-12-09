using System;

namespace Epic.OnlineServices.Auth
{
	public struct LoginOptions
	{
		public Credentials? Credentials { readonly get; set; }

		public AuthScopeFlags ScopeFlags { readonly get; set; }

		public LoginFlags LoginFlags { readonly get; set; }
	}
}
