using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct FileTransferProgressCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String Filename { readonly get; set; }

		public uint BytesTransferred { readonly get; set; }

		public uint TotalFileSizeBytes { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref FileTransferProgressCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.Filename = other.Filename;
			this.BytesTransferred = other.BytesTransferred;
			this.TotalFileSizeBytes = other.TotalFileSizeBytes;
		}
	}
}
