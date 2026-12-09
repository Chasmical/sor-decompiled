using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAdmin
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct KickOptionsInternal : ISettable<KickOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_RoomName;

		private IntPtr m_TargetUserId;

		public Utf8String RoomName
		{
			set
			{
				Helper.Set(value, ref this.m_RoomName);
			}
		}

		public ProductUserId TargetUserId
		{
			set
			{
				Helper.Set(value, ref this.m_TargetUserId);
			}
		}

		public void Set(ref KickOptions other)
		{
			this.m_ApiVersion = 1;
			this.RoomName = other.RoomName;
			this.TargetUserId = other.TargetUserId;
		}

		public void Set(ref KickOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.RoomName = other.Value.RoomName;
				this.TargetUserId = other.Value.TargetUserId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_RoomName);
			Helper.Dispose(ref this.m_TargetUserId);
		}
	}
}
