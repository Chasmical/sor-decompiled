using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct CopyFileMetadataAtIndexOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public uint Index { readonly get; set; }
	}
}
