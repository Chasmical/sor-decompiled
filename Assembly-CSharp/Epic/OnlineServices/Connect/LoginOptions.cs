using System;

namespace Epic.OnlineServices.Connect
{
	public struct LoginOptions
	{
		public Credentials? Credentials { readonly get; set; }

		public UserLoginInfo? UserLoginInfo { readonly get; set; }
	}
}
