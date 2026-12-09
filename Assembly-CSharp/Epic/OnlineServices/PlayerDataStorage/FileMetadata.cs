using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct FileMetadata
	{
		public uint FileSizeBytes { readonly get; set; }

		public Utf8String MD5Hash { readonly get; set; }

		public Utf8String Filename { readonly get; set; }

		public DateTimeOffset? LastModifiedTime { readonly get; set; }

		public uint UnencryptedDataSizeBytes { readonly get; set; }

		internal void Set(ref FileMetadataInternal other)
		{
			this.FileSizeBytes = other.FileSizeBytes;
			this.MD5Hash = other.MD5Hash;
			this.Filename = other.Filename;
			this.LastModifiedTime = other.LastModifiedTime;
			this.UnencryptedDataSizeBytes = other.UnencryptedDataSizeBytes;
		}
	}
}
