using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LogPlayerUseAbilityOptionsInternal : ISettable<LogPlayerUseAbilityOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PlayerHandle;

		private uint m_AbilityId;

		private uint m_AbilityDurationMs;

		private uint m_AbilityCooldownMs;

		public IntPtr PlayerHandle
		{
			set
			{
				this.m_PlayerHandle = value;
			}
		}

		public uint AbilityId
		{
			set
			{
				this.m_AbilityId = value;
			}
		}

		public uint AbilityDurationMs
		{
			set
			{
				this.m_AbilityDurationMs = value;
			}
		}

		public uint AbilityCooldownMs
		{
			set
			{
				this.m_AbilityCooldownMs = value;
			}
		}

		public void Set(ref LogPlayerUseAbilityOptions other)
		{
			this.m_ApiVersion = 1;
			this.PlayerHandle = other.PlayerHandle;
			this.AbilityId = other.AbilityId;
			this.AbilityDurationMs = other.AbilityDurationMs;
			this.AbilityCooldownMs = other.AbilityCooldownMs;
		}

		public void Set(ref LogPlayerUseAbilityOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.PlayerHandle = other.Value.PlayerHandle;
				this.AbilityId = other.Value.AbilityId;
				this.AbilityDurationMs = other.Value.AbilityDurationMs;
				this.AbilityCooldownMs = other.Value.AbilityCooldownMs;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_PlayerHandle);
		}
	}
}
