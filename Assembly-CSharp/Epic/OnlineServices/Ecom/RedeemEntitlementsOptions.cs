using System;

namespace Epic.OnlineServices.Ecom
{
	public struct RedeemEntitlementsOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String[] EntitlementIds { readonly get; set; }
	}
}
