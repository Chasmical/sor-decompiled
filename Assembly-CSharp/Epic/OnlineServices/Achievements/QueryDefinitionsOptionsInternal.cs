using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Achievements
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QueryDefinitionsOptionsInternal : ISettable<QueryDefinitionsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_EpicUserId_DEPRECATED;

		private IntPtr m_HiddenAchievementIds_DEPRECATED;

		private uint m_HiddenAchievementsCount_DEPRECATED;

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public EpicAccountId EpicUserId_DEPRECATED
		{
			set
			{
				Helper.Set(value, ref this.m_EpicUserId_DEPRECATED);
			}
		}

		public Utf8String[] HiddenAchievementIds_DEPRECATED
		{
			set
			{
				Helper.Set<Utf8String>(value, ref this.m_HiddenAchievementIds_DEPRECATED, true, out this.m_HiddenAchievementsCount_DEPRECATED);
			}
		}

		public void Set(ref QueryDefinitionsOptions other)
		{
			this.m_ApiVersion = 3;
			this.LocalUserId = other.LocalUserId;
			this.EpicUserId_DEPRECATED = other.EpicUserId_DEPRECATED;
			this.HiddenAchievementIds_DEPRECATED = other.HiddenAchievementIds_DEPRECATED;
		}

		public void Set(ref QueryDefinitionsOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.LocalUserId = other.Value.LocalUserId;
				this.EpicUserId_DEPRECATED = other.Value.EpicUserId_DEPRECATED;
				this.HiddenAchievementIds_DEPRECATED = other.Value.HiddenAchievementIds_DEPRECATED;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_EpicUserId_DEPRECATED);
			Helper.Dispose(ref this.m_HiddenAchievementIds_DEPRECATED);
		}
	}
}
