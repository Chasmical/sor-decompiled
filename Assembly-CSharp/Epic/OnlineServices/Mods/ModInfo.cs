using System;

namespace Epic.OnlineServices.Mods
{
	public struct ModInfo
	{
		public ModIdentifier[] Mods { readonly get; set; }

		public ModEnumerationType Type { readonly get; set; }

		internal void Set(ref ModInfoInternal other)
		{
			this.Mods = other.Mods;
			this.Type = other.Type;
		}
	}
}
