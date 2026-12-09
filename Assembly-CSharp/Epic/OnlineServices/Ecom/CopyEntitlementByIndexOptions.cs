using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyEntitlementByIndexOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public uint EntitlementIndex { readonly get; set; }
	}
}
