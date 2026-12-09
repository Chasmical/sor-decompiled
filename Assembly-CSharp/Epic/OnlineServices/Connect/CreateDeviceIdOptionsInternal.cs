using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Connect
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CreateDeviceIdOptionsInternal : ISettable<CreateDeviceIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_DeviceModel;

		public Utf8String DeviceModel
		{
			set
			{
				Helper.Set(value, ref this.m_DeviceModel);
			}
		}

		public void Set(ref CreateDeviceIdOptions other)
		{
			this.m_ApiVersion = 1;
			this.DeviceModel = other.DeviceModel;
		}

		public void Set(ref CreateDeviceIdOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.DeviceModel = other.Value.DeviceModel;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_DeviceModel);
		}
	}
}
