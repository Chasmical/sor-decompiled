using System;

namespace Epic.OnlineServices.TitleStorage
{
	public struct CopyFileMetadataByFilenameOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String Filename { readonly get; set; }
	}
}
