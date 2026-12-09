using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Achievements
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyUnlockedAchievementByIndexOptionsInternal : ISettable<CopyUnlockedAchievementByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		private uint m_AchievementIndex;

		public ProductUserId UserId
		{
			set
			{
				Helper.Set(value, ref this.m_UserId);
			}
		}

		public uint AchievementIndex
		{
			set
			{
				this.m_AchievementIndex = value;
			}
		}

		public void Set(ref CopyUnlockedAchievementByIndexOptions other)
		{
			this.m_ApiVersion = 1;
			this.UserId = other.UserId;
			this.AchievementIndex = other.AchievementIndex;
		}

		public void Set(ref CopyUnlockedAchievementByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.UserId = other.Value.UserId;
				this.AchievementIndex = other.Value.AchievementIndex;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_UserId);
		}
	}
}
