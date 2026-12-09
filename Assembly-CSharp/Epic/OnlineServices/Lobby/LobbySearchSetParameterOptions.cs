using System;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbySearchSetParameterOptions
	{
		public AttributeData? Parameter { readonly get; set; }

		public ComparisonOp ComparisonOp { readonly get; set; }
	}
}
