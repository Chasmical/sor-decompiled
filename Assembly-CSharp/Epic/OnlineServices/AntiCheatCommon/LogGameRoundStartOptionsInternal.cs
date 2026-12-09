using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LogGameRoundStartOptionsInternal : ISettable<LogGameRoundStartOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionIdentifier;

		private IntPtr m_LevelName;

		private IntPtr m_ModeName;

		private uint m_RoundTimeSeconds;

		private AntiCheatCommonGameRoundCompetitionType m_CompetitionType;

		public Utf8String SessionIdentifier
		{
			set
			{
				Helper.Set(value, ref this.m_SessionIdentifier);
			}
		}

		public Utf8String LevelName
		{
			set
			{
				Helper.Set(value, ref this.m_LevelName);
			}
		}

		public Utf8String ModeName
		{
			set
			{
				Helper.Set(value, ref this.m_ModeName);
			}
		}

		public uint RoundTimeSeconds
		{
			set
			{
				this.m_RoundTimeSeconds = value;
			}
		}

		public AntiCheatCommonGameRoundCompetitionType CompetitionType
		{
			set
			{
				this.m_CompetitionType = value;
			}
		}

		public void Set(ref LogGameRoundStartOptions other)
		{
			this.m_ApiVersion = 2;
			this.SessionIdentifier = other.SessionIdentifier;
			this.LevelName = other.LevelName;
			this.ModeName = other.ModeName;
			this.RoundTimeSeconds = other.RoundTimeSeconds;
			this.CompetitionType = other.CompetitionType;
		}

		public void Set(ref LogGameRoundStartOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.SessionIdentifier = other.Value.SessionIdentifier;
				this.LevelName = other.Value.LevelName;
				this.ModeName = other.Value.ModeName;
				this.RoundTimeSeconds = other.Value.RoundTimeSeconds;
				this.CompetitionType = other.Value.CompetitionType;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_SessionIdentifier);
			Helper.Dispose(ref this.m_LevelName);
			Helper.Dispose(ref this.m_ModeName);
		}
	}
}
