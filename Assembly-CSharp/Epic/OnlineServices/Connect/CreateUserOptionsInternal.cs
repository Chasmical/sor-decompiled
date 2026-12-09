using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Connect
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CreateUserOptionsInternal : ISettable<CreateUserOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ContinuanceToken;

		public ContinuanceToken ContinuanceToken
		{
			set
			{
				Helper.Set(value, ref this.m_ContinuanceToken);
			}
		}

		public void Set(ref CreateUserOptions other)
		{
			this.m_ApiVersion = 1;
			this.ContinuanceToken = other.ContinuanceToken;
		}

		public void Set(ref CreateUserOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.ContinuanceToken = other.Value.ContinuanceToken;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ContinuanceToken);
		}
	}
}
