using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Presence
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct PresenceModificationSetJoinInfoOptionsInternal : ISettable<PresenceModificationSetJoinInfoOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_JoinInfo;

		public Utf8String JoinInfo
		{
			set
			{
				Helper.Set(value, ref this.m_JoinInfo);
			}
		}

		public void Set(ref PresenceModificationSetJoinInfoOptions other)
		{
			this.m_ApiVersion = 1;
			this.JoinInfo = other.JoinInfo;
		}

		public void Set(ref PresenceModificationSetJoinInfoOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.JoinInfo = other.Value.JoinInfo;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_JoinInfo);
		}
	}
}
