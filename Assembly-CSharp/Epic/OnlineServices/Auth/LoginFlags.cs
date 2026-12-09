using System;

namespace Epic.OnlineServices.Auth
{
	[Flags]
	public enum LoginFlags : ulong
	{
		None = 0UL,
		NoUserInterface = 1UL
	}
}
