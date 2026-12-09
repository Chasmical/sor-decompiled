using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAudio
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SetInputDeviceSettingsOptionsInternal : ISettable<SetInputDeviceSettingsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RealDeviceId;

		private int m_PlatformAEC;

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public Utf8String RealDeviceId
		{
			set
			{
				Helper.Set(value, ref this.m_RealDeviceId);
			}
		}

		public bool PlatformAEC
		{
			set
			{
				Helper.Set(value, ref this.m_PlatformAEC);
			}
		}

		public void Set(ref SetInputDeviceSettingsOptions other)
		{
			this.m_ApiVersion = 1;
			this.LocalUserId = other.LocalUserId;
			this.RealDeviceId = other.RealDeviceId;
			this.PlatformAEC = other.PlatformAEC;
		}

		public void Set(ref SetInputDeviceSettingsOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.LocalUserId = other.Value.LocalUserId;
				this.RealDeviceId = other.Value.RealDeviceId;
				this.PlatformAEC = other.Value.PlatformAEC;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_RealDeviceId);
		}
	}
}
