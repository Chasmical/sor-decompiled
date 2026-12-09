using System;

namespace Epic.OnlineServices.RTC
{
	public struct JoinRoomOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public Utf8String ClientBaseUrl { readonly get; set; }

		public Utf8String ParticipantToken { readonly get; set; }

		public ProductUserId ParticipantId { readonly get; set; }

		public JoinRoomFlags Flags { readonly get; set; }

		public bool ManualAudioInputEnabled { readonly get; set; }

		public bool ManualAudioOutputEnabled { readonly get; set; }
	}
}
