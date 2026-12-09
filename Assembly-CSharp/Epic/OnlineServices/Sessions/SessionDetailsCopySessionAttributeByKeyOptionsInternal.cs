using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SessionDetailsCopySessionAttributeByKeyOptionsInternal : ISettable<SessionDetailsCopySessionAttributeByKeyOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AttrKey;

		public Utf8String AttrKey
		{
			set
			{
				Helper.Set(value, ref this.m_AttrKey);
			}
		}

		public void Set(ref SessionDetailsCopySessionAttributeByKeyOptions other)
		{
			this.m_ApiVersion = 1;
			this.AttrKey = other.AttrKey;
		}

		public void Set(ref SessionDetailsCopySessionAttributeByKeyOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.AttrKey = other.Value.AttrKey;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_AttrKey);
		}
	}
}
