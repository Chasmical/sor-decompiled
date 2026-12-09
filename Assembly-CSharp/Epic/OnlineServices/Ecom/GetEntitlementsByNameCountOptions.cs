using System;

namespace Epic.OnlineServices.Ecom
{
	public struct GetEntitlementsByNameCountOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String EntitlementName { readonly get; set; }
	}
}
