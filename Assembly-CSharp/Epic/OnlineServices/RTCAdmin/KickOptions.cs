using System;

namespace Epic.OnlineServices.RTCAdmin
{
	public struct KickOptions
	{
		public Utf8String RoomName { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }
	}
}
