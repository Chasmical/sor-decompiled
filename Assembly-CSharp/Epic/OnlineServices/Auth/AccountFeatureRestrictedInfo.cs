using System;

namespace Epic.OnlineServices.Auth
{
	public struct AccountFeatureRestrictedInfo
	{
		public Utf8String VerificationURI { readonly get; set; }

		internal void Set(ref AccountFeatureRestrictedInfoInternal other)
		{
			this.VerificationURI = other.VerificationURI;
		}
	}
}
