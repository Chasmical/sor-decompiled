using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Achievements
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct AddNotifyAchievementsUnlockedV2OptionsInternal : ISettable<AddNotifyAchievementsUnlockedV2Options>, IDisposable
	{
		private int m_ApiVersion;

		public void Set(ref AddNotifyAchievementsUnlockedV2Options other)
		{
			this.m_ApiVersion = 2;
		}

		public void Set(ref AddNotifyAchievementsUnlockedV2Options? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
			}
		}

		public void Dispose()
		{
		}
	}
}
