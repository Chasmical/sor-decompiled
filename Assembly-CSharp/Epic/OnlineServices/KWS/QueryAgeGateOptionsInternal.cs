using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.KWS
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QueryAgeGateOptionsInternal : ISettable<QueryAgeGateOptions>, IDisposable
	{
		private int m_ApiVersion;

		public void Set(ref QueryAgeGateOptions other)
		{
			this.m_ApiVersion = 1;
		}

		public void Set(ref QueryAgeGateOptions? other)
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
