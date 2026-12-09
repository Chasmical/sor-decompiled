using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct QueryFileOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String Filename { readonly get; set; }
	}
}
