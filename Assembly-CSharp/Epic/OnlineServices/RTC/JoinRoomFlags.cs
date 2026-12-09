using System;

namespace Epic.OnlineServices.RTC
{
	[Flags]
	public enum JoinRoomFlags : uint
	{
		None = 0U,
		EnableEcho = 1U,
		EnableDatachannel = 4U
	}
}
