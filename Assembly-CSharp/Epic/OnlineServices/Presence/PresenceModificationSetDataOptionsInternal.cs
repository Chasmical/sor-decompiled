using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Presence
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct PresenceModificationSetDataOptionsInternal : ISettable<PresenceModificationSetDataOptions>, IDisposable
	{
		private int m_ApiVersion;

		private int m_RecordsCount;

		private IntPtr m_Records;

		public DataRecord[] Records
		{
			set
			{
				Helper.Set<DataRecord, DataRecordInternal>(ref value, ref this.m_Records, out this.m_RecordsCount);
			}
		}

		public void Set(ref PresenceModificationSetDataOptions other)
		{
			this.m_ApiVersion = 1;
			this.Records = other.Records;
		}

		public void Set(ref PresenceModificationSetDataOptions? other)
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
