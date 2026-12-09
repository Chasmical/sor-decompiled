using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAudio
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyOutputDeviceInformationByIndexOptionsInternal : ISettable<CopyOutputDeviceInformationByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_DeviceIndex;

		public uint DeviceIndex
		{
			set
			{
				this.m_DeviceIndex = value;
			}
		}

		public void Set(ref CopyOutputDeviceInformationByIndexOptions other)
		{
			this.m_ApiVersion = 1;
			this.DeviceIndex = other.DeviceIndex;
		}

		public void Set(ref CopyOutputDeviceInformationByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.DeviceIndex = other.Value.DeviceIndex;
			}
		}

		public void Dispose()
		{
		}
	}
}
