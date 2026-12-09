using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SessionSearchGetSearchResultCountOptionsInternal : ISettable<SessionSearchGetSearchResultCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		public void Set(ref SessionSearchGetSearchResultCountOptions other)
		{
			this.m_ApiVersion = 1;
		}

		public void Set(ref SessionSearchGetSearchResultCountOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
			}
		}

		public void Dispose()
		{
		}
	}
}
