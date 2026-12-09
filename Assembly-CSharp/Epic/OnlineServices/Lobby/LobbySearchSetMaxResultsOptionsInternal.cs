using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LobbySearchSetMaxResultsOptionsInternal : ISettable<LobbySearchSetMaxResultsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_MaxResults;

		public uint MaxResults
		{
			set
			{
				this.m_MaxResults = value;
			}
		}

		public void Set(ref LobbySearchSetMaxResultsOptions other)
		{
			this.m_ApiVersion = 1;
			this.MaxResults = other.MaxResults;
		}

		public void Set(ref LobbySearchSetMaxResultsOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.MaxResults = other.Value.MaxResults;
			}
		}

		public void Dispose()
		{
		}
	}
}
