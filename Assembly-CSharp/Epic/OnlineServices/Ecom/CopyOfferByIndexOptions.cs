using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyOfferByIndexOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public uint OfferIndex { readonly get; set; }
	}
}
