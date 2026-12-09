using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyLobbyDetailsHandleByUiEventIdOptionsInternal : ISettable<CopyLobbyDetailsHandleByUiEventIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private ulong m_UiEventId;

		public ulong UiEventId
		{
			set
			{
				this.m_UiEventId = value;
			}
		}

		public void Set(ref CopyLobbyDetailsHandleByUiEventIdOptions other)
		{
			this.m_ApiVersion = 1;
			this.UiEventId = other.UiEventId;
		}

		public void Set(ref CopyLobbyDetailsHandleByUiEventIdOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.UiEventId = other.Value.UiEventId;
			}
		}

		public void Dispose()
		{
		}
	}
}
