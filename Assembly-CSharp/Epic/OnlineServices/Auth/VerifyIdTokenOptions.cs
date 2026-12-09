using System;

namespace Epic.OnlineServices.Auth
{
	public struct VerifyIdTokenOptions
	{
		public IdToken? IdToken { readonly get; set; }
	}
}
