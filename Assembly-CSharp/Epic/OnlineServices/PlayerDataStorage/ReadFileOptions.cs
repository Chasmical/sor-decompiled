using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct ReadFileOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String Filename { readonly get; set; }

		public uint ReadChunkLengthBytes { readonly get; set; }

		public OnReadFileDataCallback ReadFileDataCallback { readonly get; set; }

		public OnFileTransferProgressCallback FileTransferProgressCallback { readonly get; set; }
	}
}
