using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct SetOutputDeviceSettingsOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RealDeviceId { readonly get; set; }
	}
}
