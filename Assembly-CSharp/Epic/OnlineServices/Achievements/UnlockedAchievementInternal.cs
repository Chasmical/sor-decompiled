using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Achievements
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct UnlockedAchievementInternal : IGettable<UnlockedAchievement>, ISettable<UnlockedAchievement>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AchievementId;

		private long m_UnlockTime;

		public Utf8String AchievementId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_AchievementId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_AchievementId);
			}
		}

		public DateTimeOffset? UnlockTime
		{
			get
			{
				DateTimeOffset? dateTimeOffset;
				Helper.Get(this.m_UnlockTime, out dateTimeOffset);
				return dateTimeOffset;
			}
			set
			{
				Helper.Set(value, ref this.m_UnlockTime);
			}
		}

		public void Set(ref UnlockedAchievement other)
		{
			this.m_ApiVersion = 1;
			this.AchievementId = other.AchievementId;
			this.UnlockTime = other.UnlockTime;
		}

		public void Set(ref UnlockedAchievement? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.AchievementId = other.Value.AchievementId;
				this.UnlockTime = other.Value.UnlockTime;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_AchievementId);
		}

		public void Get(out UnlockedAchievement output)
		{
			output = default(UnlockedAchievement);
			output.Set(ref this);
		}
	}
}
