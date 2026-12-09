using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogPlayerSpawnOptions
	{
		public IntPtr SpawnedPlayerHandle { readonly get; set; }

		public uint TeamId { readonly get; set; }

		public uint CharacterId { readonly get; set; }
	}
}
