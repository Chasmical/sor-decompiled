using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct AddNotifyAudioBeforeRenderOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public bool UnmixedAudio { readonly get; set; }
	}
}
