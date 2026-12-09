using System;

namespace Epic.OnlineServices.P2P
{
	public struct GetNextReceivedPacketSizeOptions
	{
		internal byte[] m_RequestedChannel;

		public ProductUserId LocalUserId { readonly get; set; }

		public byte? RequestedChannel
		{
			get
			{
				if (this.m_RequestedChannel == null)
				{
					return null;
				}
				return new byte?(this.m_RequestedChannel[0]);
			}
			set
			{
				if (value != null)
				{
					if (this.m_RequestedChannel == null)
					{
						this.m_RequestedChannel = new byte[1];
					}
					this.m_RequestedChannel[0] = value.Value;
					return;
				}
				this.m_RequestedChannel = null;
			}
		}
	}
}
