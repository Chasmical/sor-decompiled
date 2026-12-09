using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Logging
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LogMessageInternal : IGettable<LogMessage>, ISettable<LogMessage>, IDisposable
	{
		private IntPtr m_Category;

		private IntPtr m_Message;

		private LogLevel m_Level;

		public Utf8String Category
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Category, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Category);
			}
		}

		public Utf8String Message
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Message, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Message);
			}
		}

		public LogLevel Level
		{
			get
			{
				return this.m_Level;
			}
			set
			{
				this.m_Level = value;
			}
		}

		public void Set(ref LogMessage other)
		{
			this.Category = other.Category;
			this.Message = other.Message;
			this.Level = other.Level;
		}

		public void Set(ref LogMessage? other)
		{
			if (other != null)
			{
				this.Category = other.Value.Category;
				this.Message = other.Value.Message;
				this.Level = other.Value.Level;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Category);
			Helper.Dispose(ref this.m_Message);
		}

		public void Get(out LogMessage output)
		{
			output = default(LogMessage);
			output.Set(ref this);
		}
	}
}
