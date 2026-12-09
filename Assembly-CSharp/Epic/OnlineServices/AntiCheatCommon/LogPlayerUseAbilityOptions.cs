using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogPlayerUseAbilityOptions
	{
		public IntPtr PlayerHandle { readonly get; set; }

		public uint AbilityId { readonly get; set; }

		public uint AbilityDurationMs { readonly get; set; }

		public uint AbilityCooldownMs { readonly get; set; }
	}
}
