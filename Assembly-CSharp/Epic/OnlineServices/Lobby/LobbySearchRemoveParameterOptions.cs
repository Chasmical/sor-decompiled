using System;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbySearchRemoveParameterOptions
	{
		public Utf8String Key { readonly get; set; }

		public ComparisonOp ComparisonOp { readonly get; set; }
	}
}
