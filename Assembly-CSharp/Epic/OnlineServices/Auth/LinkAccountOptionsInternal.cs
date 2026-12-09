using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Auth
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LinkAccountOptionsInternal : ISettable<LinkAccountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private LinkAccountFlags m_LinkAccountFlags;

		private IntPtr m_ContinuanceToken;

		private IntPtr m_LocalUserId;

		public LinkAccountFlags LinkAccountFlags
		{
			set
			{
				this.m_LinkAccountFlags = value;
			}
		}

		public ContinuanceToken ContinuanceToken
		{
			set
			{
				Helper.Set(value, ref this.m_ContinuanceToken);
			}
		}

		public EpicAccountId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public void Set(ref LinkAccountOptions other)
		{
			this.m_ApiVersion = 1;
			this.LinkAccountFlags = other.LinkAccountFlags;
			this.ContinuanceToken = other.ContinuanceToken;
			this.LocalUserId = other.LocalUserId;
		}

		public void Set(ref LinkAccountOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.LinkAccountFlags = other.Value.LinkAccountFlags;
				this.ContinuanceToken = other.Value.ContinuanceToken;
				this.LocalUserId = other.Value.LocalUserId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ContinuanceToken);
			Helper.Dispose(ref this.m_LocalUserId);
		}
	}
}
