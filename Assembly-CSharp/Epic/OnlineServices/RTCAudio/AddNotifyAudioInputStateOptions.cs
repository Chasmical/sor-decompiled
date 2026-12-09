using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct AddNotifyAudioInputStateOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }
	}
}
