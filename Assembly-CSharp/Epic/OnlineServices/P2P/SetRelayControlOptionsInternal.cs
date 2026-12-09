using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SetRelayControlOptionsInternal : ISettable<SetRelayControlOptions>, IDisposable
	{
		private int m_ApiVersion;

		private RelayControl m_RelayControl;

		public RelayControl RelayControl
		{
			set
			{
				this.m_RelayControl = value;
			}
		}

		public void Set(ref SetRelayControlOptions other)
		{
			this.m_ApiVersion = 1;
			this.RelayControl = other.RelayControl;
		}

		public void Set(ref SetRelayControlOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.RelayControl = other.Value.RelayControl;
			}
		}

		public void Dispose()
		{
		}
	}
}
