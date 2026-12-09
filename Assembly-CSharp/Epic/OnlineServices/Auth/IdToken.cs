using System;

namespace Epic.OnlineServices.Auth
{
	public struct IdToken
	{
		public EpicAccountId AccountId { readonly get; set; }

		public Utf8String JsonWebToken { readonly get; set; }

		internal void Set(ref IdTokenInternal other)
		{
			this.AccountId = other.AccountId;
			this.JsonWebToken = other.JsonWebToken;
		}
	}
}
