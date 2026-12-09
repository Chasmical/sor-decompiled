using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAdmin
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyUserTokenByIndexOptionsInternal : ISettable<CopyUserTokenByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_UserTokenIndex;

		private uint m_QueryId;

		public uint UserTokenIndex
		{
			set
			{
				this.m_UserTokenIndex = value;
			}
		}

		public uint QueryId
		{
			set
			{
				this.m_QueryId = value;
			}
		}

		public void Set(ref CopyUserTokenByIndexOptions other)
		{
			this.m_ApiVersion = 2;
			this.UserTokenIndex = other.UserTokenIndex;
			this.QueryId = other.QueryId;
		}

		public void Set(ref CopyUserTokenByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.UserTokenIndex = other.Value.UserTokenIndex;
				this.QueryId = other.Value.QueryId;
			}
		}

		public void Dispose()
		{
		}
	}
}
