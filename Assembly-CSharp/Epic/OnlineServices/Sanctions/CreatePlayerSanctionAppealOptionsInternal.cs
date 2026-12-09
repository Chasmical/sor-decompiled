using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sanctions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CreatePlayerSanctionAppealOptionsInternal : ISettable<CreatePlayerSanctionAppealOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private SanctionAppealReason m_Reason;

		private IntPtr m_ReferenceId;

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public SanctionAppealReason Reason
		{
			set
			{
				this.m_Reason = value;
			}
		}

		public Utf8String ReferenceId
		{
			set
			{
				Helper.Set(value, ref this.m_ReferenceId);
			}
		}

		public void Set(ref CreatePlayerSanctionAppealOptions other)
		{
			this.m_ApiVersion = 1;
			this.LocalUserId = other.LocalUserId;
			this.Reason = other.Reason;
			this.ReferenceId = other.ReferenceId;
		}

		public void Set(ref CreatePlayerSanctionAppealOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.LocalUserId = other.Value.LocalUserId;
				this.Reason = other.Value.Reason;
				this.ReferenceId = other.Value.ReferenceId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_ReferenceId);
		}
	}
}
