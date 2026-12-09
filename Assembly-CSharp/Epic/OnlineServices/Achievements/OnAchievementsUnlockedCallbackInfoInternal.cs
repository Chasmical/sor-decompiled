using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Achievements
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct OnAchievementsUnlockedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnAchievementsUnlockedCallbackInfo>, ISettable<OnAchievementsUnlockedCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_UserId;

		private uint m_AchievementsCount;

		private IntPtr m_AchievementIds;

		public object ClientData
		{
			get
			{
				object obj;
				Helper.Get(this.m_ClientData, out obj);
				return obj;
			}
			set
			{
				Helper.Set(value, ref this.m_ClientData);
			}
		}

		public IntPtr ClientDataAddress
		{
			get
			{
				return this.m_ClientData;
			}
		}

		public ProductUserId UserId
		{
			get
			{
				ProductUserId productUserId;
				Helper.Get<ProductUserId>(this.m_UserId, out productUserId);
				return productUserId;
			}
			set
			{
				Helper.Set(value, ref this.m_UserId);
			}
		}

		public Utf8String[] AchievementIds
		{
			get
			{
				Utf8String[] array;
				Helper.Get<Utf8String>(this.m_AchievementIds, out array, this.m_AchievementsCount, true);
				return array;
			}
			set
			{
				Helper.Set<Utf8String>(value, ref this.m_AchievementIds, true, out this.m_AchievementsCount);
			}
		}

		public void Set(ref OnAchievementsUnlockedCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.UserId = other.UserId;
			this.AchievementIds = other.AchievementIds;
		}

		public void Set(ref OnAchievementsUnlockedCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.UserId = other.Value.UserId;
				this.AchievementIds = other.Value.AchievementIds;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_UserId);
			Helper.Dispose(ref this.m_AchievementIds);
		}

		public void Get(out OnAchievementsUnlockedCallbackInfo output)
		{
			output = default(OnAchievementsUnlockedCallbackInfo);
			output.Set(ref this);
		}
	}
}
