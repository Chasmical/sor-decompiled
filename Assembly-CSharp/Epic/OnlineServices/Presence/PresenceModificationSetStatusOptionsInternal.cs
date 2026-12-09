using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Presence
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct PresenceModificationSetStatusOptionsInternal : ISettable<PresenceModificationSetStatusOptions>, IDisposable
	{
		private int m_ApiVersion;

		private Status m_Status;

		public Status Status
		{
			set
			{
				this.m_Status = value;
			}
		}

		public void Set(ref PresenceModificationSetStatusOptions other)
		{
			this.m_ApiVersion = 1;
			this.Status = other.Status;
		}

		public void Set(ref PresenceModificationSetStatusOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Status = other.Value.Status;
			}
		}

		public void Dispose()
		{
		}
	}
}
