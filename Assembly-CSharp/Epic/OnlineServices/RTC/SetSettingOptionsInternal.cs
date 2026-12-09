using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTC
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SetSettingOptionsInternal : ISettable<SetSettingOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SettingName;

		private IntPtr m_SettingValue;

		public Utf8String SettingName
		{
			set
			{
				Helper.Set(value, ref this.m_SettingName);
			}
		}

		public Utf8String SettingValue
		{
			set
			{
				Helper.Set(value, ref this.m_SettingValue);
			}
		}

		public void Set(ref SetSettingOptions other)
		{
			this.m_ApiVersion = 1;
			this.SettingName = other.SettingName;
			this.SettingValue = other.SettingValue;
		}

		public void Set(ref SetSettingOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.SettingName = other.Value.SettingName;
				this.SettingValue = other.Value.SettingValue;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_SettingName);
			Helper.Dispose(ref this.m_SettingValue);
		}
	}
}
