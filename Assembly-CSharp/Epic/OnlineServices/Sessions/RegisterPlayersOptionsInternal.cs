using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct RegisterPlayersOptionsInternal : ISettable<RegisterPlayersOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SessionName;

		private IntPtr m_PlayersToRegister;

		private uint m_PlayersToRegisterCount;

		public Utf8String SessionName
		{
			set
			{
				Helper.Set(value, ref this.m_SessionName);
			}
		}

		public ProductUserId[] PlayersToRegister
		{
			set
			{
				Helper.Set<ProductUserId>(value, ref this.m_PlayersToRegister, out this.m_PlayersToRegisterCount);
			}
		}

		public void Set(ref RegisterPlayersOptions other)
		{
			this.m_ApiVersion = 3;
			this.SessionName = other.SessionName;
			this.PlayersToRegister = other.PlayersToRegister;
		}

		public void Set(ref RegisterPlayersOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.SessionName = other.Value.SessionName;
				this.PlayersToRegister = other.Value.PlayersToRegister;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_SessionName);
			Helper.Dispose(ref this.m_PlayersToRegister);
		}
	}
}
