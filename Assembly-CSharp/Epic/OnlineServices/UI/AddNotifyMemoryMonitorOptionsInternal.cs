using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.UI
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct AddNotifyMemoryMonitorOptionsInternal : ISettable<AddNotifyMemoryMonitorOptions>, IDisposable
	{
		private int m_ApiVersion;

		public void Set(ref AddNotifyMemoryMonitorOptions other)
		{
			this.m_ApiVersion = 1;
		}

		public void Set(ref AddNotifyMemoryMonitorOptions? other)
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
