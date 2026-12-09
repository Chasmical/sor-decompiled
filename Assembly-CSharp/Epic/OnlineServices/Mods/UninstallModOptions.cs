using System;

namespace Epic.OnlineServices.Mods
{
	public struct UninstallModOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public ModIdentifier? Mod { readonly get; set; }
	}
}
