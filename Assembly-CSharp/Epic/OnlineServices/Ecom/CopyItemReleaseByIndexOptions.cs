using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyItemReleaseByIndexOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String ItemId { readonly get; set; }

		public uint ReleaseIndex { readonly get; set; }
	}
}
