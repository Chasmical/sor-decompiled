using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LobbyModificationSetBucketIdOptionsInternal : ISettable<LobbyModificationSetBucketIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_BucketId;

		public Utf8String BucketId
		{
			set
			{
				Helper.Set(value, ref this.m_BucketId);
			}
		}

		public void Set(ref LobbyModificationSetBucketIdOptions other)
		{
			this.m_ApiVersion = 1;
			this.BucketId = other.BucketId;
		}

		public void Set(ref LobbyModificationSetBucketIdOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.BucketId = other.Value.BucketId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_BucketId);
		}
	}
}
