using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct ReadFileDataCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String Filename { readonly get; set; }

		public uint TotalFileSizeBytes { readonly get; set; }

		public bool IsLastChunk { readonly get; set; }

		public ArraySegment<byte> DataChunk { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref ReadFileDataCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.Filename = other.Filename;
			this.TotalFileSizeBytes = other.TotalFileSizeBytes;
			this.IsLastChunk = other.IsLastChunk;
			this.DataChunk = other.DataChunk;
		}
	}
}
