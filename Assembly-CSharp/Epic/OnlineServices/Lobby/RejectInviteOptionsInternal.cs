using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct RejectInviteOptionsInternal : ISettable<RejectInviteOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_InviteId;

		private IntPtr m_LocalUserId;

		public Utf8String InviteId
		{
			set
			{
				Helper.Set(value, ref this.m_InviteId);
			}
		}

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public void Set(ref RejectInviteOptions other)
		{
			this.m_ApiVersion = 1;
			this.InviteId = other.InviteId;
			this.LocalUserId = other.LocalUserId;
		}

		public void Set(ref RejectInviteOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.InviteId = other.Value.InviteId;
				this.LocalUserId = other.Value.LocalUserId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_InviteId);
			Helper.Dispose(ref this.m_LocalUserId);
		}
	}
}
