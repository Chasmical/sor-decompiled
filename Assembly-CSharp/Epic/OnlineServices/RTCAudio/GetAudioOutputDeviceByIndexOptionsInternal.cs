using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAudio
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct GetAudioOutputDeviceByIndexOptionsInternal : ISettable<GetAudioOutputDeviceByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_DeviceInfoIndex;

		public uint DeviceInfoIndex
		{
			set
			{
				this.m_DeviceInfoIndex = value;
			}
		}

		public void Set(ref GetAudioOutputDeviceByIndexOptions other)
		{
			this.m_ApiVersion = 1;
			this.DeviceInfoIndex = other.DeviceInfoIndex;
		}

		public void Set(ref GetAudioOutputDeviceByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.DeviceInfoIndex = other.Value.DeviceInfoIndex;
			}
		}

		public void Dispose()
		{
		}
	}
}
