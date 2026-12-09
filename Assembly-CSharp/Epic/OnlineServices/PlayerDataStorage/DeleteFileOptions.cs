using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct DeleteFileOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String Filename { readonly get; set; }
	}
}
