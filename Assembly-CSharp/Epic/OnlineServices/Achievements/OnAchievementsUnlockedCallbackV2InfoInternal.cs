using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Achievements
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct OnAchievementsUnlockedCallbackV2InfoInternal : ICallbackInfoInternal, IGettable<OnAchievementsUnlockedCallbackV2Info>, ISettable<OnAchievementsUnlockedCallbackV2Info>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_UserId;

		private IntPtr m_AchievementId;

		private long m_UnlockTime;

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

		public void Set(ref OnAchievementsUnlockedCallbackV2Info other)
		{
			this.ClientData = other.ClientData;
			this.UserId = other.UserId;
			this.AchievementId = other.AchievementId;
			this.UnlockTime = other.UnlockTime;
		}

		public void Set(ref OnAchievementsUnlockedCallbackV2Info? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.UserId = other.Value.UserId;
				this.AchievementId = other.Value.AchievementId;
				this.UnlockTime = other.Value.UnlockTime;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_UserId);
			Helper.Dispose(ref this.m_AchievementId);
		}

		public void Get(out OnAchievementsUnlockedCallbackV2Info output)
		{
			output = default(OnAchievementsUnlockedCallbackV2Info);
			output.Set(ref this);
		}
	}
}
