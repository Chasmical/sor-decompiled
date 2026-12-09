using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Auth
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CopyIdTokenOptionsInternal : ISettable<CopyIdTokenOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AccountId;

		public EpicAccountId AccountId
		{
			set
			{
				Helper.Set(value, ref this.m_AccountId);
			}
		}

		public void Set(ref CopyIdTokenOptions other)
		{
			this.m_ApiVersion = 1;
			this.AccountId = other.AccountId;
		}

		public void Set(ref CopyIdTokenOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.AccountId = other.Value.AccountId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_AccountId);
		}
	}
}
