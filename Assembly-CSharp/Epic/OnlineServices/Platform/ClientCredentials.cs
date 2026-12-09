using System;

namespace Epic.OnlineServices.Platform
{
	public struct ClientCredentials
	{
		public Utf8String ClientId { readonly get; set; }

		public Utf8String ClientSecret { readonly get; set; }

		internal void Set(ref ClientCredentialsInternal other)
		{
			this.ClientId = other.ClientId;
			this.ClientSecret = other.ClientSecret;
		}
	}
}
