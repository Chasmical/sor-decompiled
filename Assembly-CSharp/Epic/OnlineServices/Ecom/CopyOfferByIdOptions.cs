using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyOfferByIdOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String OfferId { readonly get; set; }
	}
}
