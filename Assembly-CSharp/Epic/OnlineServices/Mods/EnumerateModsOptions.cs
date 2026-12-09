using System;

namespace Epic.OnlineServices.Mods
{
	public struct EnumerateModsOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public ModEnumerationType Type { readonly get; set; }
	}
}
