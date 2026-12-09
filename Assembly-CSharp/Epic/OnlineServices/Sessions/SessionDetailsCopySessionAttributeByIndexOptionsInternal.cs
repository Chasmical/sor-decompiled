using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SessionDetailsCopySessionAttributeByIndexOptionsInternal : ISettable<SessionDetailsCopySessionAttributeByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_AttrIndex;

		public uint AttrIndex
		{
			set
			{
				this.m_AttrIndex = value;
			}
		}

		public void Set(ref SessionDetailsCopySessionAttributeByIndexOptions other)
		{
			this.m_ApiVersion = 1;
			this.AttrIndex = other.AttrIndex;
		}

		public void Set(ref SessionDetailsCopySessionAttributeByIndexOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.AttrIndex = other.Value.AttrIndex;
			}
		}

		public void Dispose()
		{
		}
	}
}
