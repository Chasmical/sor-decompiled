using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct UpdateSendingVolumeOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public float Volume { readonly get; set; }
	}
}
