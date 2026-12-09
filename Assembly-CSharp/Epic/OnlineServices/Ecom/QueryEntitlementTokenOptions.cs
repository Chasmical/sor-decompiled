using System;

namespace Epic.OnlineServices.Ecom
{
	public struct QueryEntitlementTokenOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String[] EntitlementNames { readonly get; set; }
	}
}
