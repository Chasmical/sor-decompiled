using System;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbyModificationAddAttributeOptions
	{
		public AttributeData? Attribute { readonly get; set; }

		public LobbyAttributeVisibility Visibility { readonly get; set; }
	}
}
