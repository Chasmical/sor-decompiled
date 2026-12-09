using System;

namespace Epic.OnlineServices.Auth
{
	public struct DeletePersistentAuthOptions
	{
		public Utf8String RefreshToken { readonly get; set; }
	}
}
