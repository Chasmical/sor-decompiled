using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct DuplicateFileOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String SourceFilename { readonly get; set; }

		public Utf8String DestinationFilename { readonly get; set; }
	}
}
