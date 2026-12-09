using System;

namespace Epic.OnlineServices.Lobby
{
	public struct Attribute
	{
		public AttributeData? Data { readonly get; set; }

		public LobbyAttributeVisibility Visibility { readonly get; set; }

		internal void Set(ref AttributeInternal other)
		{
			this.Data = other.Data;
			this.Visibility = other.Visibility;
		}
	}
}
