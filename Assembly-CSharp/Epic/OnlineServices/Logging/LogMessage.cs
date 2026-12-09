using System;

namespace Epic.OnlineServices.Logging
{
	public struct LogMessage
	{
		public Utf8String Category { readonly get; set; }

		public Utf8String Message { readonly get; set; }

		public LogLevel Level { readonly get; set; }

		internal void Set(ref LogMessageInternal other)
		{
			this.Category = other.Category;
			this.Message = other.Message;
			this.Level = other.Level;
		}
	}
}
