using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyEntitlementByIdOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String EntitlementId { readonly get; set; }
	}
}
