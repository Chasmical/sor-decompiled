using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct OutputDeviceInformation
	{
		public bool DefaultDevice { readonly get; set; }

		public Utf8String DeviceId { readonly get; set; }

		public Utf8String DeviceName { readonly get; set; }

		internal void Set(ref OutputDeviceInformationInternal other)
		{
			this.DefaultDevice = other.DefaultDevice;
			this.DeviceId = other.DeviceId;
			this.DeviceName = other.DeviceName;
		}
	}
}
