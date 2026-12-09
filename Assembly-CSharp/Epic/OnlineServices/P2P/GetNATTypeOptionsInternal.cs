using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct GetNATTypeOptionsInternal : ISettable<GetNATTypeOptions>, IDisposable
	{
		private int m_ApiVersion;

		public void Set(ref GetNATTypeOptions other)
		{
			this.m_ApiVersion = 1;
		}

		public void Set(ref GetNATTypeOptions? other)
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
