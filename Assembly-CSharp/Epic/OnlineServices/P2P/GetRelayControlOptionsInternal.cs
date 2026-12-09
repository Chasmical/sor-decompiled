using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct GetRelayControlOptionsInternal : ISettable<GetRelayControlOptions>, IDisposable
	{
		private int m_ApiVersion;

		public void Set(ref GetRelayControlOptions other)
		{
			this.m_ApiVersion = 1;
		}

		public void Set(ref GetRelayControlOptions? other)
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
