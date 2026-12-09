using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct SetAudioOutputSettingsOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String DeviceId { readonly get; set; }

		public float Volume { readonly get; set; }
	}
}
