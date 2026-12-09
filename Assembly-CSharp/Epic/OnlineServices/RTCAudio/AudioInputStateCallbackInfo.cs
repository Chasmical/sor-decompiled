using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct AudioInputStateCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public RTCAudioInputStatus Status { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref AudioInputStateCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.RoomName = other.RoomName;
			this.Status = other.Status;
		}
	}
}
