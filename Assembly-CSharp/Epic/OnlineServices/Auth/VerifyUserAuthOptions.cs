using System;

namespace Epic.OnlineServices.Auth
{
	public struct VerifyUserAuthOptions
	{
		public Token? AuthToken { readonly get; set; }
	}
}
