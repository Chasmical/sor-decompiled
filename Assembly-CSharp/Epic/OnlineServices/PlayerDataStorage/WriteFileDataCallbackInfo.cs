using System;

namespace Epic.OnlineServices.PlayerDataStorage
{
	public struct WriteFileDataCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String Filename { readonly get; set; }

		public uint DataBufferLengthBytes { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref WriteFileDataCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.Filename = other.Filename;
			this.DataBufferLengthBytes = other.DataBufferLengthBytes;
		}
	}
}
