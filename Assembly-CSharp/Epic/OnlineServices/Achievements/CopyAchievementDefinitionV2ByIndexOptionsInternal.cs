using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Achievements
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyAchievementDefinitionV2ByIndexOptionsInternal : ISettable<CopyAchievementDefinitionV2ByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_AchievementIndex;

		public uint AchievementIndex
		{
			set
			{
				this.m_AchievementIndex = value;
			}
		}

		public void Set(ref CopyAchievementDefinitionV2ByIndexOptions other)
		{
			this.m_ApiVersion = 2;
			this.AchievementIndex = other.AchievementIndex;
		}

		public void Set(ref CopyAchievementDefinitionV2ByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.AchievementIndex = other.Value.AchievementIndex;
			}
		}

		public void Dispose()
		{
		}
	}
}
