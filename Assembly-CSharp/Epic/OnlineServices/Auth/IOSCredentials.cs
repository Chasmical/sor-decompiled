using System;

namespace Epic.OnlineServices.Auth
{
	public struct IOSCredentials
	{
		public Utf8String Id { readonly get; set; }

		public Utf8String Token { readonly get; set; }

		public LoginCredentialType Type { readonly get; set; }

		public IOSCredentialsSystemAuthCredentialsOptions? SystemAuthCredentialsOptions { readonly get; set; }

		public ExternalCredentialType ExternalType { readonly get; set; }

		internal void Set(ref IOSCredentialsInternal other)
		{
			this.Id = other.Id;
			this.Token = other.Token;
			this.Type = other.Type;
			this.SystemAuthCredentialsOptions = other.SystemAuthCredentialsOptions;
			this.ExternalType = other.ExternalType;
		}
	}
}
