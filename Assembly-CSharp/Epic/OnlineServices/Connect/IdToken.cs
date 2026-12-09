using System;

namespace Epic.OnlineServices.Connect
{
	public struct IdToken
	{
		public ProductUserId ProductUserId { readonly get; set; }

		public Utf8String JsonWebToken { readonly get; set; }

		internal void Set(ref IdTokenInternal other)
		{
			this.ProductUserId = other.ProductUserId;
			this.JsonWebToken = other.JsonWebToken;
		}
	}
}
