using System;

namespace Epic.OnlineServices.Connect
{
	public struct Credentials
	{
		public Utf8String Token { readonly get; set; }

		public ExternalCredentialType Type { readonly get; set; }

		internal void Set(ref CredentialsInternal other)
		{
			this.Token = other.Token;
			this.Type = other.Type;
		}
	}
}
