using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct AudioOutputStateCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public RTCAudioOutputStatus Status { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref AudioOutputStateCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.RoomName = other.RoomName;
			this.Status = other.Status;
		}
	}
}
