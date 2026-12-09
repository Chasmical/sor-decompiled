using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Leaderboards
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyLeaderboardRecordByUserIdOptionsInternal : ISettable<CopyLeaderboardRecordByUserIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		public ProductUserId UserId
		{
			set
			{
				Helper.Set(value, ref this.m_UserId);
			}
		}

		public void Set(ref CopyLeaderboardRecordByUserIdOptions other)
		{
			this.m_ApiVersion = 2;
			this.UserId = other.UserId;
		}

		public void Set(ref CopyLeaderboardRecordByUserIdOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.UserId = other.Value.UserId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_UserId);
		}
	}
}
