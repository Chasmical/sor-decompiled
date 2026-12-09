using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyOfferImageInfoByIndexOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String OfferId { readonly get; set; }

		public uint ImageInfoIndex { readonly get; set; }
	}
}
