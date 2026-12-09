using System;

namespace Epic.OnlineServices.Auth
{
	public struct Token
	{
		public Utf8String App { readonly get; set; }

		public Utf8String ClientId { readonly get; set; }

		public EpicAccountId AccountId { readonly get; set; }

		public Utf8String AccessToken { readonly get; set; }

		public double ExpiresIn { readonly get; set; }

		public Utf8String ExpiresAt { readonly get; set; }

		public AuthTokenType AuthType { readonly get; set; }

		public Utf8String RefreshToken { readonly get; set; }

		public double RefreshExpiresIn { readonly get; set; }

		public Utf8String RefreshExpiresAt { readonly get; set; }

		internal void Set(ref TokenInternal other)
		{
			this.App = other.App;
			this.ClientId = other.ClientId;
			this.AccountId = other.AccountId;
			this.AccessToken = other.AccessToken;
			this.ExpiresIn = other.ExpiresIn;
			this.ExpiresAt = other.ExpiresAt;
			this.AuthType = other.AuthType;
			this.RefreshToken = other.RefreshToken;
			this.RefreshExpiresIn = other.RefreshExpiresIn;
			this.RefreshExpiresAt = other.RefreshExpiresAt;
		}
	}
}
