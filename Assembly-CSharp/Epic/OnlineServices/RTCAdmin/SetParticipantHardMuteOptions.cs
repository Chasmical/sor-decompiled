using System;

namespace Epic.OnlineServices.RTCAdmin
{
	public struct SetParticipantHardMuteOptions
	{
		public Utf8String RoomName { readonly get; set; }

		public ProductUserId TargetUserId { readonly get; set; }

		public bool Mute { readonly get; set; }
	}
}
