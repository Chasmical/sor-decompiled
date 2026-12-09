using System;

namespace Epic.OnlineServices.RTCData
{
	public struct AddNotifyDataReceivedOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }
	}
}
