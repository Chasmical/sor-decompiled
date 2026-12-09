using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAudio
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SetAudioInputSettingsOptionsInternal : ISettable<SetAudioInputSettingsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_DeviceId;

		private float m_Volume;

		private int m_PlatformAEC;

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public Utf8String DeviceId
		{
			set
			{
				Helper.Set(value, ref this.m_DeviceId);
			}
		}

		public float Volume
		{
			set
			{
				this.m_Volume = value;
			}
		}

		public bool PlatformAEC
		{
			set
			{
				Helper.Set(value, ref this.m_PlatformAEC);
			}
		}

		public void Set(ref SetAudioInputSettingsOptions other)
		{
			this.m_ApiVersion = 1;
			this.LocalUserId = other.LocalUserId;
			this.DeviceId = other.DeviceId;
			this.Volume = other.Volume;
			this.PlatformAEC = other.PlatformAEC;
		}

		public void Set(ref SetAudioInputSettingsOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.LocalUserId = other.Value.LocalUserId;
				this.DeviceId = other.Value.DeviceId;
				this.Volume = other.Value.Volume;
				this.PlatformAEC = other.Value.PlatformAEC;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_DeviceId);
		}
	}
}
