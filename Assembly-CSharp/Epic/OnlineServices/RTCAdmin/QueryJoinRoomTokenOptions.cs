using System;

namespace Epic.OnlineServices.RTCAdmin
{
	public struct QueryJoinRoomTokenOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public ProductUserId[] TargetUserIds { readonly get; set; }

		public Utf8String TargetUserIpAddresses { readonly get; set; }
	}
}
