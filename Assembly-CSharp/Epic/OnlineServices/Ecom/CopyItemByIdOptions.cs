using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyItemByIdOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String ItemId { readonly get; set; }
	}
}
