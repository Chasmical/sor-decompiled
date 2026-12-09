using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Achievements
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct DefinitionV2Internal : IGettable<DefinitionV2>, ISettable<DefinitionV2>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AchievementId;

		private IntPtr m_UnlockedDisplayName;

		private IntPtr m_UnlockedDescription;

		private IntPtr m_LockedDisplayName;

		private IntPtr m_LockedDescription;

		private IntPtr m_FlavorText;

		private IntPtr m_UnlockedIconURL;

		private IntPtr m_LockedIconURL;

		private int m_IsHidden;

		private uint m_StatThresholdsCount;

		private IntPtr m_StatThresholds;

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

		public Utf8String UnlockedDisplayName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_UnlockedDisplayName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_UnlockedDisplayName);
			}
		}

		public Utf8String UnlockedDescription
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_UnlockedDescription, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_UnlockedDescription);
			}
		}

		public Utf8String LockedDisplayName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_LockedDisplayName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_LockedDisplayName);
			}
		}

		public Utf8String LockedDescription
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_LockedDescription, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_LockedDescription);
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

		public Utf8String UnlockedIconURL
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_UnlockedIconURL, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_UnlockedIconURL);
			}
		}

		public Utf8String LockedIconURL
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_LockedIconURL, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_LockedIconURL);
			}
		}

		public bool IsHidden
		{
			get
			{
				bool flag;
				Helper.Get(this.m_IsHidden, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_IsHidden);
			}
		}

		public StatThresholds[] StatThresholds
		{
			get
			{
				StatThresholds[] array;
				Helper.Get<StatThresholdsInternal, StatThresholds>(this.m_StatThresholds, out array, this.m_StatThresholdsCount);
				return array;
			}
			set
			{
				Helper.Set<StatThresholds, StatThresholdsInternal>(ref value, ref this.m_StatThresholds, out this.m_StatThresholdsCount);
			}
		}

		public void Set(ref DefinitionV2 other)
		{
			this.m_ApiVersion = 2;
			this.AchievementId = other.AchievementId;
			this.UnlockedDisplayName = other.UnlockedDisplayName;
			this.UnlockedDescription = other.UnlockedDescription;
			this.LockedDisplayName = other.LockedDisplayName;
			this.LockedDescription = other.LockedDescription;
			this.FlavorText = other.FlavorText;
			this.UnlockedIconURL = other.UnlockedIconURL;
			this.LockedIconURL = other.LockedIconURL;
			this.IsHidden = other.IsHidden;
			this.StatThresholds = other.StatThresholds;
		}

		public void Set(ref DefinitionV2? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.AchievementId = other.Value.AchievementId;
				this.UnlockedDisplayName = other.Value.UnlockedDisplayName;
				this.UnlockedDescription = other.Value.UnlockedDescription;
				this.LockedDisplayName = other.Value.LockedDisplayName;
				this.LockedDescription = other.Value.LockedDescription;
				this.FlavorText = other.Value.FlavorText;
				this.UnlockedIconURL = other.Value.UnlockedIconURL;
				this.LockedIconURL = other.Value.LockedIconURL;
				this.IsHidden = other.Value.IsHidden;
				this.StatThresholds = other.Value.StatThresholds;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_AchievementId);
			Helper.Dispose(ref this.m_UnlockedDisplayName);
			Helper.Dispose(ref this.m_UnlockedDescription);
			Helper.Dispose(ref this.m_LockedDisplayName);
			Helper.Dispose(ref this.m_LockedDescription);
			Helper.Dispose(ref this.m_FlavorText);
			Helper.Dispose(ref this.m_UnlockedIconURL);
			Helper.Dispose(ref this.m_LockedIconURL);
			Helper.Dispose(ref this.m_StatThresholds);
		}

		public void Get(out DefinitionV2 output)
		{
			output = default(DefinitionV2);
			output.Set(ref this);
		}
	}
}
