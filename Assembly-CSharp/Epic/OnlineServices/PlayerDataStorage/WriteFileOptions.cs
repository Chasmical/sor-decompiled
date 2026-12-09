using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct WriteFileOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String Filename { readonly get; set; }

		public uint ChunkLengthBytes { readonly get; set; }

		public OnWriteFileDataCallback WriteFileDataCallback { readonly get; set; }

		public OnFileTransferProgressCallback FileTransferProgressCallback { readonly get; set; }
	}
}
