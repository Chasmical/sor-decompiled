using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyOfferItemByIndexOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String OfferId { readonly get; set; }

		public uint ItemIndex { readonly get; set; }
	}
}
