using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAudio
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct GetAudioOutputDevicesCountOptionsInternal : ISettable<GetAudioOutputDevicesCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		public void Set(ref GetAudioOutputDevicesCountOptions other)
		{
			this.m_ApiVersion = 1;
		}

		public void Set(ref GetAudioOutputDevicesCountOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
			}
		}

		public void Dispose()
		{
		}
	}
}
