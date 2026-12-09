using System;

namespace Epic.OnlineServices.RTCAdmin
{
	public struct UserToken
	{
		public ProductUserId ProductUserId { readonly get; set; }

		public Utf8String Token { readonly get; set; }

		internal void Set(ref UserTokenInternal other)
		{
			this.ProductUserId = other.ProductUserId;
			this.Token = other.Token;
		}
	}
}
