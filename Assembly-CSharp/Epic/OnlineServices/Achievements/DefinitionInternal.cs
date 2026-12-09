using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Achievements
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct DefinitionInternal : IGettable<Definition>, ISettable<Definition>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AchievementId;

		private IntPtr m_DisplayName;

		private IntPtr m_Description;

		private IntPtr m_LockedDisplayName;

		private IntPtr m_LockedDescription;

		private IntPtr m_HiddenDescription;

		private IntPtr m_CompletionDescription;

		private IntPtr m_UnlockedIconId;

		private IntPtr m_LockedIconId;

		private int m_IsHidden;

		private int m_StatThresholdsCount;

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

		public Utf8String HiddenDescription
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_HiddenDescription, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_HiddenDescription);
			}
		}

		public Utf8String CompletionDescription
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_CompletionDescription, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_CompletionDescription);
			}
		}

		public Utf8String UnlockedIconId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_UnlockedIconId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_UnlockedIconId);
			}
		}

		public Utf8String LockedIconId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_LockedIconId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_LockedIconId);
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

		public void Set(ref Definition other)
		{
			this.m_ApiVersion = 1;
			this.AchievementId = other.AchievementId;
			this.DisplayName = other.DisplayName;
			this.Description = other.Description;
			this.LockedDisplayName = other.LockedDisplayName;
			this.LockedDescription = other.LockedDescription;
			this.HiddenDescription = other.HiddenDescription;
			this.CompletionDescription = other.CompletionDescription;
			this.UnlockedIconId = other.UnlockedIconId;
			this.LockedIconId = other.LockedIconId;
			this.IsHidden = other.IsHidden;
			this.StatThresholds = other.StatThresholds;
		}

		public void Set(ref Definition? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.AchievementId = other.Value.AchievementId;
				this.DisplayName = other.Value.DisplayName;
				this.Description = other.Value.Description;
				this.LockedDisplayName = other.Value.LockedDisplayName;
				this.LockedDescription = other.Value.LockedDescription;
				this.HiddenDescription = other.Value.HiddenDescription;
				this.CompletionDescription = other.Value.CompletionDescription;
				this.UnlockedIconId = other.Value.UnlockedIconId;
				this.LockedIconId = other.Value.LockedIconId;
				this.IsHidden = other.Value.IsHidden;
				this.StatThresholds = other.Value.StatThresholds;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_AchievementId);
			Helper.Dispose(ref this.m_DisplayName);
			Helper.Dispose(ref this.m_Description);
			Helper.Dispose(ref this.m_LockedDisplayName);
			Helper.Dispose(ref this.m_LockedDescription);
			Helper.Dispose(ref this.m_HiddenDescription);
			Helper.Dispose(ref this.m_CompletionDescription);
			Helper.Dispose(ref this.m_UnlockedIconId);
			Helper.Dispose(ref this.m_LockedIconId);
			Helper.Dispose(ref this.m_StatThresholds);
		}

		public void Get(out Definition output)
		{
			output = default(Definition);
			output.Set(ref this);
		}
	}
}
