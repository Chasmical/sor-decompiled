using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Achievements
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct PlayerStatInfoInternal : IGettable<PlayerStatInfo>, ISettable<PlayerStatInfo>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Name;

		private int m_CurrentValue;

		private int m_ThresholdValue;

		public Utf8String Name
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Name, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Name);
			}
		}

		public int CurrentValue
		{
			get
			{
				return this.m_CurrentValue;
			}
			set
			{
				this.m_CurrentValue = value;
			}
		}

		public int ThresholdValue
		{
			get
			{
				return this.m_ThresholdValue;
			}
			set
			{
				this.m_ThresholdValue = value;
			}
		}

		public void Set(ref PlayerStatInfo other)
		{
			this.m_ApiVersion = 1;
			this.Name = other.Name;
			this.CurrentValue = other.CurrentValue;
			this.ThresholdValue = other.ThresholdValue;
		}

		public void Set(ref PlayerStatInfo? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Name = other.Value.Name;
				this.CurrentValue = other.Value.CurrentValue;
				this.ThresholdValue = other.Value.ThresholdValue;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Name);
		}

		public void Get(out PlayerStatInfo output)
		{
			output = default(PlayerStatInfo);
			output.Set(ref this);
		}
	}
}
