using System;

namespace Epic.OnlineServices.Ecom
{
	public struct QueryOwnershipBySandboxIdsOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String[] SandboxIds { readonly get; set; }
	}
}
