using System;

namespace Epic.OnlineServices.Ecom
{
	public struct SandboxIdItemOwnership
	{
		public Utf8String SandboxId { readonly get; set; }

		public Utf8String[] OwnedCatalogItemIds { readonly get; set; }

		internal void Set(ref SandboxIdItemOwnershipInternal other)
		{
			this.SandboxId = other.SandboxId;
			this.OwnedCatalogItemIds = other.OwnedCatalogItemIds;
		}
	}
}
