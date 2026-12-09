using System;

namespace Epic.OnlineServices.RTC
{
	public struct BlockParticipantOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public ProductUserId ParticipantId { readonly get; set; }

		public bool Blocked { readonly get; set; }
	}
}
