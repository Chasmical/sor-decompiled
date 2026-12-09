using System;

namespace Epic.OnlineServices.TitleStorage
{
	public struct QueryFileListOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String[] ListOfTags { readonly get; set; }
	}
}
