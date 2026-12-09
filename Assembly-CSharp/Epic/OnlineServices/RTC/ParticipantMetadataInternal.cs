using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTC
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct ParticipantMetadataInternal : IGettable<ParticipantMetadata>, ISettable<ParticipantMetadata>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Key;

		private IntPtr m_Value;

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

		public Utf8String Value
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Value, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Value);
			}
		}

		public void Set(ref ParticipantMetadata other)
		{
			this.m_ApiVersion = 1;
			this.Key = other.Key;
			this.Value = other.Value;
		}

		public void Set(ref ParticipantMetadata? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Key = other.Value.Key;
				this.Value = other.Value.Value;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Key);
			Helper.Dispose(ref this.m_Value);
		}

		public void Get(out ParticipantMetadata output)
		{
			output = default(ParticipantMetadata);
			output.Set(ref this);
		}
	}
}
