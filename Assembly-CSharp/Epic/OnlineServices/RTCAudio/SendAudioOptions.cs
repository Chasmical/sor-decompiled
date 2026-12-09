using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct SendAudioOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public AudioBuffer? Buffer { readonly get; set; }
	}
}
