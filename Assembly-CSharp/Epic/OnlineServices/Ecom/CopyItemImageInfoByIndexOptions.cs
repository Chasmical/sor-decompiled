using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyItemImageInfoByIndexOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String ItemId { readonly get; set; }

		public uint ImageInfoIndex { readonly get; set; }
	}
}
