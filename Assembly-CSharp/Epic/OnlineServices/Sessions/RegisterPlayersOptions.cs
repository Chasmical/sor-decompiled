using System;

namespace Epic.OnlineServices.Sessions
{
	public struct RegisterPlayersOptions
	{
		public Utf8String SessionName { readonly get; set; }

		public ProductUserId[] PlayersToRegister { readonly get; set; }
	}
}
