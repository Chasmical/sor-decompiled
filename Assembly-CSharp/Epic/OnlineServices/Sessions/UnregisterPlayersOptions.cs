using System;

namespace Epic.OnlineServices.Sessions
{
	public struct UnregisterPlayersOptions
	{
		public Utf8String SessionName { readonly get; set; }

		public ProductUserId[] PlayersToUnregister { readonly get; set; }
	}
}
