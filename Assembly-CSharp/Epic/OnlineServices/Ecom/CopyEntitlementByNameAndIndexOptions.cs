using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyEntitlementByNameAndIndexOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String EntitlementName { readonly get; set; }

		public uint Index { readonly get; set; }
	}
}
