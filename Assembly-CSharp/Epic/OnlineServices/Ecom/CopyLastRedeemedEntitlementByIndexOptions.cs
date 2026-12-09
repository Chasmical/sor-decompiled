using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyLastRedeemedEntitlementByIndexOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public uint RedeemedEntitlementIndex { readonly get; set; }
	}
}
