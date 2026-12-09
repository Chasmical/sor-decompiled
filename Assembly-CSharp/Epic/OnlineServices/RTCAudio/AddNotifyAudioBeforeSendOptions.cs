using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct AddNotifyAudioBeforeSendOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }
	}
}
