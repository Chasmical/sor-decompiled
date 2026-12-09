using System;

namespace Epic.OnlineServices.Sanctions
{
	public struct PlayerSanction
	{
		public long TimePlaced { readonly get; set; }

		public Utf8String Action { readonly get; set; }

		public long TimeExpires { readonly get; set; }

		public Utf8String ReferenceId { readonly get; set; }

		internal void Set(ref PlayerSanctionInternal other)
		{
			this.TimePlaced = other.TimePlaced;
			this.Action = other.Action;
			this.TimeExpires = other.TimeExpires;
			this.ReferenceId = other.ReferenceId;
		}
	}
}
