using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Stats
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct IngestDataInternal : IGettable<IngestData>, ISettable<IngestData>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_StatName;

		private int m_IngestAmount;

		public Utf8String StatName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_StatName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_StatName);
			}
		}

		public int IngestAmount
		{
			get
			{
				return this.m_IngestAmount;
			}
			set
			{
				this.m_IngestAmount = value;
			}
		}

		public void Set(ref IngestData other)
		{
			this.m_ApiVersion = 1;
			this.StatName = other.StatName;
			this.IngestAmount = other.IngestAmount;
		}

		public void Set(ref IngestData? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.StatName = other.Value.StatName;
				this.IngestAmount = other.Value.IngestAmount;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_StatName);
		}

		public void Get(out IngestData output)
		{
			output = default(IngestData);
			output.Set(ref this);
		}
	}
}
