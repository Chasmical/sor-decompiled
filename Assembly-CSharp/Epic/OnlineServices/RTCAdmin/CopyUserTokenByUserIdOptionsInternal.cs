using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAdmin
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyUserTokenByUserIdOptionsInternal : ISettable<CopyUserTokenByUserIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		private uint m_QueryId;

		public ProductUserId TargetUserId
		{
			set
			{
				Helper.Set(value, ref this.m_TargetUserId);
			}
		}

		public uint QueryId
		{
			set
			{
				this.m_QueryId = value;
			}
		}

		public void Set(ref CopyUserTokenByUserIdOptions other)
		{
			this.m_ApiVersion = 2;
			this.TargetUserId = other.TargetUserId;
			this.QueryId = other.QueryId;
		}

		public void Set(ref CopyUserTokenByUserIdOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.TargetUserId = other.Value.TargetUserId;
				this.QueryId = other.Value.QueryId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_TargetUserId);
		}
	}
}
