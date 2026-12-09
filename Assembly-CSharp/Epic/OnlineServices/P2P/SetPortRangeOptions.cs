using System;

namespace Epic.OnlineServices.P2P
{
	public struct SetPortRangeOptions
	{
		public ushort Port { readonly get; set; }

		public ushort MaxAdditionalPortsToTry { readonly get; set; }
	}
}
