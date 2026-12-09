using System;

namespace Epic.OnlineServices.Ecom
{
	public struct ItemOwnership
	{
		public Utf8String Id { readonly get; set; }

		public OwnershipStatus OwnershipStatus { readonly get; set; }

		internal void Set(ref ItemOwnershipInternal other)
		{
			this.Id = other.Id;
			this.OwnershipStatus = other.OwnershipStatus;
		}
	}
}
