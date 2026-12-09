using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.UI
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SetDisplayPreferenceOptionsInternal : ISettable<SetDisplayPreferenceOptions>, IDisposable
	{
		private int m_ApiVersion;

		private NotificationLocation m_NotificationLocation;

		public NotificationLocation NotificationLocation
		{
			set
			{
				this.m_NotificationLocation = value;
			}
		}

		public void Set(ref SetDisplayPreferenceOptions other)
		{
			this.m_ApiVersion = 1;
			this.NotificationLocation = other.NotificationLocation;
		}

		public void Set(ref SetDisplayPreferenceOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.NotificationLocation = other.Value.NotificationLocation;
			}
		}

		public void Dispose()
		{
		}
	}
}
