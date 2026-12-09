using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct AddNotifyAudioOutputStateOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }
	}
}
