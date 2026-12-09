using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Stats
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct StatInternal : IGettable<Stat>, ISettable<Stat>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Name;

		private long m_StartTime;

		private long m_EndTime;

		private int m_Value;

		public Utf8String Name
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Name, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Name);
			}
		}

		public DateTimeOffset? StartTime
		{
			get
			{
				DateTimeOffset? dateTimeOffset;
				Helper.Get(this.m_StartTime, out dateTimeOffset);
				return dateTimeOffset;
			}
			set
			{
				Helper.Set(value, ref this.m_StartTime);
			}
		}

		public DateTimeOffset? EndTime
		{
			get
			{
				DateTimeOffset? dateTimeOffset;
				Helper.Get(this.m_EndTime, out dateTimeOffset);
				return dateTimeOffset;
			}
			set
			{
				Helper.Set(value, ref this.m_EndTime);
			}
		}

		public int Value
		{
			get
			{
				return this.m_Value;
			}
			set
			{
				this.m_Value = value;
			}
		}

		public void Set(ref Stat other)
		{
			this.m_ApiVersion = 1;
			this.Name = other.Name;
			this.StartTime = other.StartTime;
			this.EndTime = other.EndTime;
			this.Value = other.Value;
		}

		public void Set(ref Stat? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Name = other.Value.Name;
				this.StartTime = other.Value.StartTime;
				this.EndTime = other.Value.EndTime;
				this.Value = other.Value.Value;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Name);
		}

		public void Get(out Stat output)
		{
			output = default(Stat);
			output.Set(ref this);
		}
	}
}
