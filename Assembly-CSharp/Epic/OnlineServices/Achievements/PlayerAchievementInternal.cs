using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Achievements
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct PlayerAchievementInternal : IGettable<PlayerAchievement>, ISettable<PlayerAchievement>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AchievementId;

		private double m_Progress;

		private long m_UnlockTime;

		private int m_StatInfoCount;

		private IntPtr m_StatInfo;

		private IntPtr m_DisplayName;

		private IntPtr m_Description;

		private IntPtr m_IconURL;

		private IntPtr m_FlavorText;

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

		public double Progress
		{
			get
			{
				return this.m_Progress;
			}
			set
			{
				this.m_Progress = value;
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

		public PlayerStatInfo[] StatInfo
		{
			get
			{
				PlayerStatInfo[] array;
				Helper.Get<PlayerStatInfoInternal, PlayerStatInfo>(this.m_StatInfo, out array, this.m_StatInfoCount);
				return array;
			}
			set
			{
				Helper.Set<PlayerStatInfo, PlayerStatInfoInternal>(ref value, ref this.m_StatInfo, out this.m_StatInfoCount);
			}
		}

		public Utf8String DisplayName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_DisplayName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_DisplayName);
			}
		}

		public Utf8String Description
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Description, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Description);
			}
		}

		public Utf8String IconURL
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_IconURL, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_IconURL);
			}
		}

		public Utf8String FlavorText
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_FlavorText, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_FlavorText);
			}
		}

		public void Set(ref PlayerAchievement other)
		{
			this.m_ApiVersion = 2;
			this.AchievementId = other.AchievementId;
			this.Progress = other.Progress;
			this.UnlockTime = other.UnlockTime;
			this.StatInfo = other.StatInfo;
			this.DisplayName = other.DisplayName;
			this.Description = other.Description;
			this.IconURL = other.IconURL;
			this.FlavorText = other.FlavorText;
		}

		public void Set(ref PlayerAchievement? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.AchievementId = other.Value.AchievementId;
				this.Progress = other.Value.Progress;
				this.UnlockTime = other.Value.UnlockTime;
				this.StatInfo = other.Value.StatInfo;
				this.DisplayName = other.Value.DisplayName;
				this.Description = other.Value.Description;
				this.IconURL = other.Value.IconURL;
				this.FlavorText = other.Value.FlavorText;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_AchievementId);
			Helper.Dispose(ref this.m_StatInfo);
			Helper.Dispose(ref this.m_DisplayName);
			Helper.Dispose(ref this.m_Description);
			Helper.Dispose(ref this.m_IconURL);
			Helper.Dispose(ref this.m_FlavorText);
		}

		public void Get(out PlayerAchievement output)
		{
			output = default(PlayerAchievement);
			output.Set(ref this);
		}
	}
}
