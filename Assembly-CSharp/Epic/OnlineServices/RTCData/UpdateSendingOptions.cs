using System;

namespace Epic.OnlineServices.RTCData
{
	public struct UpdateSendingOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public bool DataEnabled { readonly get; set; }
	}
}
