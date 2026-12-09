using System;

namespace Epic.OnlineServices.RTCData
{
	public struct DataReceivedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public ArraySegment<byte> Data { readonly get; set; }

		public ProductUserId ParticipantId { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref DataReceivedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.RoomName = other.RoomName;
			this.Data = other.Data;
			this.ParticipantId = other.ParticipantId;
		}
	}
}
