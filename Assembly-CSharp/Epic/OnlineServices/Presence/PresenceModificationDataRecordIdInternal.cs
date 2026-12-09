using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Presence
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct PresenceModificationDataRecordIdInternal : IGettable<PresenceModificationDataRecordId>, ISettable<PresenceModificationDataRecordId>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Key;

		public Utf8String Key
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Key, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Key);
			}
		}

		public void Set(ref PresenceModificationDataRecordId other)
		{
			this.m_ApiVersion = 1;
			this.Key = other.Key;
		}

		public void Set(ref PresenceModificationDataRecordId? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Key = other.Value.Key;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Key);
		}

		public void Get(out PresenceModificationDataRecordId output)
		{
			output = default(PresenceModificationDataRecordId);
			output.Set(ref this);
		}
	}
}
