using System;

namespace Epic.OnlineServices.RTCData
{
	public struct SendDataOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public ArraySegment<byte> Data { readonly get; set; }
	}
}
