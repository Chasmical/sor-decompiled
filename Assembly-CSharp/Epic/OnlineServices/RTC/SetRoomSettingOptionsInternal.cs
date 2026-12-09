using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTC
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SetRoomSettingOptionsInternal : ISettable<SetRoomSettingOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_SettingName;

		private IntPtr m_SettingValue;

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public Utf8String RoomName
		{
			set
			{
				Helper.Set(value, ref this.m_RoomName);
			}
		}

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

		public void Set(ref SetRoomSettingOptions other)
		{
			this.m_ApiVersion = 1;
			this.LocalUserId = other.LocalUserId;
			this.RoomName = other.RoomName;
			this.SettingName = other.SettingName;
			this.SettingValue = other.SettingValue;
		}

		public void Set(ref SetRoomSettingOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.LocalUserId = other.Value.LocalUserId;
				this.RoomName = other.Value.RoomName;
				this.SettingName = other.Value.SettingName;
				this.SettingValue = other.Value.SettingValue;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_RoomName);
			Helper.Dispose(ref this.m_SettingName);
			Helper.Dispose(ref this.m_SettingValue);
		}
	}
}
