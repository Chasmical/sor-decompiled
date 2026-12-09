using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct SetInputDeviceSettingsOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RealDeviceId { readonly get; set; }

		public bool PlatformAEC { readonly get; set; }
	}
}
