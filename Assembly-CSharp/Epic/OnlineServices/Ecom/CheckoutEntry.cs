using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CheckoutEntry
	{
		public Utf8String OfferId { readonly get; set; }

		internal void Set(ref CheckoutEntryInternal other)
		{
			this.OfferId = other.OfferId;
		}
	}
}
