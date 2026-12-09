using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct AudioBeforeSendCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public AudioBuffer? Buffer { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref AudioBeforeSendCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.RoomName = other.RoomName;
			this.Buffer = other.Buffer;
		}
	}
}
