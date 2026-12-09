using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Presence
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct PresenceModificationDeleteDataOptionsInternal : ISettable<PresenceModificationDeleteDataOptions>, IDisposable
	{
		private int m_ApiVersion;

		private int m_RecordsCount;

		private IntPtr m_Records;

		public PresenceModificationDataRecordId[] Records
		{
			set
			{
				Helper.Set<PresenceModificationDataRecordId, PresenceModificationDataRecordIdInternal>(ref value, ref this.m_Records, out this.m_RecordsCount);
			}
		}

		public void Set(ref PresenceModificationDeleteDataOptions other)
		{
			this.m_ApiVersion = 1;
			this.Records = other.Records;
		}

		public void Set(ref PresenceModificationDeleteDataOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Records = other.Value.Records;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Records);
		}
	}
}
