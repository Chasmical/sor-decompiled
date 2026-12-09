using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct SetAudioInputSettingsOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String DeviceId { readonly get; set; }

		public float Volume { readonly get; set; }

		public bool PlatformAEC { readonly get; set; }
	}
}
