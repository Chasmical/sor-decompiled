using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogGameRoundStartOptions
	{
		public Utf8String SessionIdentifier { readonly get; set; }

		public Utf8String LevelName { readonly get; set; }

		public Utf8String ModeName { readonly get; set; }

		public uint RoundTimeSeconds { readonly get; set; }

		public AntiCheatCommonGameRoundCompetitionType CompetitionType { readonly get; set; }
	}
}
