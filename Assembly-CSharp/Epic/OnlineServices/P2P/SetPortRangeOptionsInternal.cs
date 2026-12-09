using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SetPortRangeOptionsInternal : ISettable<SetPortRangeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private ushort m_Port;

		private ushort m_MaxAdditionalPortsToTry;

		public ushort Port
		{
			set
			{
				this.m_Port = value;
			}
		}

		public ushort MaxAdditionalPortsToTry
		{
			set
			{
				this.m_MaxAdditionalPortsToTry = value;
			}
		}

		public void Set(ref SetPortRangeOptions other)
		{
			this.m_ApiVersion = 1;
			this.Port = other.Port;
			this.MaxAdditionalPortsToTry = other.MaxAdditionalPortsToTry;
		}

		public void Set(ref SetPortRangeOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Port = other.Value.Port;
				this.MaxAdditionalPortsToTry = other.Value.MaxAdditionalPortsToTry;
			}
		}

		public void Dispose()
		{
		}
	}
}
