using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SessionSearchCopySearchResultByIndexOptionsInternal : ISettable<SessionSearchCopySearchResultByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_SessionIndex;

		public uint SessionIndex
		{
			set
			{
				this.m_SessionIndex = value;
			}
		}

		public void Set(ref SessionSearchCopySearchResultByIndexOptions other)
		{
			this.m_ApiVersion = 1;
			this.SessionIndex = other.SessionIndex;
		}

		public void Set(ref SessionSearchCopySearchResultByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.SessionIndex = other.Value.SessionIndex;
			}
		}

		public void Dispose()
		{
		}
	}
}
