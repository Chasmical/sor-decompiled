using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct UpdateParticipantVolumeOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public ProductUserId ParticipantId { readonly get; set; }

		public float Volume { readonly get; set; }
	}
}
