using System;

namespace Epic.OnlineServices.Auth
{
	public struct PinGrantInfo
	{
		public Utf8String UserCode { readonly get; set; }

		public Utf8String VerificationURI { readonly get; set; }

		public int ExpiresIn { readonly get; set; }

		public Utf8String VerificationURIComplete { readonly get; set; }

		internal void Set(ref PinGrantInfoInternal other)
		{
			this.UserCode = other.UserCode;
			this.VerificationURI = other.VerificationURI;
			this.ExpiresIn = other.ExpiresIn;
			this.VerificationURIComplete = other.VerificationURIComplete;
		}
	}
}
