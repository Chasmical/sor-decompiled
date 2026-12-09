using System;

namespace Epic.OnlineServices.RTCData
{
	public struct UpdateReceivingOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public ProductUserId ParticipantId { readonly get; set; }

		public bool DataEnabled { readonly get; set; }
	}
}
