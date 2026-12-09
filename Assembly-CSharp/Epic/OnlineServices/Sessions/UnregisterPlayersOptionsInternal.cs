using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct UnregisterPlayersOptionsInternal : ISettable<UnregisterPlayersOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		private IntPtr m_PlayersToUnregister;

		private uint m_PlayersToUnregisterCount;

		public Utf8String SessionName
		{
			set
			{
				Helper.Set(value, ref this.m_SessionName);
			}
		}

		public ProductUserId[] PlayersToUnregister
		{
			set
			{
				Helper.Set<ProductUserId>(value, ref this.m_PlayersToUnregister, out this.m_PlayersToUnregisterCount);
			}
		}

		public void Set(ref UnregisterPlayersOptions other)
		{
			this.m_ApiVersion = 2;
			this.SessionName = other.SessionName;
			this.PlayersToUnregister = other.PlayersToUnregister;
		}

		public void Set(ref UnregisterPlayersOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.SessionName = other.Value.SessionName;
				this.PlayersToUnregister = other.Value.PlayersToUnregister;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_SessionName);
			Helper.Dispose(ref this.m_PlayersToUnregister);
		}
	}
}
