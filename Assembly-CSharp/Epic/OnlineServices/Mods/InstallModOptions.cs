using System;

namespace Epic.OnlineServices.Mods
{
	public struct InstallModOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public ModIdentifier? Mod { readonly get; set; }

		public bool RemoveAfterExit { readonly get; set; }
	}
}
