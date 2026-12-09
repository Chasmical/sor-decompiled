using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Achievements
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyAchievementDefinitionByIndexOptionsInternal : ISettable<CopyAchievementDefinitionByIndexOptions>, IDisposable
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

		public void Set(ref CopyAchievementDefinitionByIndexOptions other)
		{
			this.m_ApiVersion = 1;
			this.AchievementIndex = other.AchievementIndex;
		}

		public void Set(ref CopyAchievementDefinitionByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.AchievementIndex = other.Value.AchievementIndex;
			}
		}

		public void Dispose()
		{
		}
	}
}
