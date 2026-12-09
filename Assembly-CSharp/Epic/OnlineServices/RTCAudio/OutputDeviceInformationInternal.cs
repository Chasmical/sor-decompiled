using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAudio
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct OutputDeviceInformationInternal : IGettable<OutputDeviceInformation>, ISettable<OutputDeviceInformation>, IDisposable
	{
		private int m_ApiVersion;

		private int m_DefaultDevice;

		private IntPtr m_DeviceId;

		private IntPtr m_DeviceName;

		public bool DefaultDevice
		{
			get
			{
				bool flag;
				Helper.Get(this.m_DefaultDevice, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_DefaultDevice);
			}
		}

		public Utf8String DeviceId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_DeviceId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_DeviceId);
			}
		}

		public Utf8String DeviceName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_DeviceName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_DeviceName);
			}
		}

		public void Set(ref OutputDeviceInformation other)
		{
			this.m_ApiVersion = 1;
			this.DefaultDevice = other.DefaultDevice;
			this.DeviceId = other.DeviceId;
			this.DeviceName = other.DeviceName;
		}

		public void Set(ref OutputDeviceInformation? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.DefaultDevice = other.Value.DefaultDevice;
				this.DeviceId = other.Value.DeviceId;
				this.DeviceName = other.Value.DeviceName;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_DeviceId);
			Helper.Dispose(ref this.m_DeviceName);
		}

		public void Get(out OutputDeviceInformation output)
		{
			output = default(OutputDeviceInformation);
			output.Set(ref this);
		}
	}
}
