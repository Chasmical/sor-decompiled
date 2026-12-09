using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Reports
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SendPlayerBehaviorReportOptionsInternal : ISettable<SendPlayerBehaviorReportOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ReporterUserId;

		private IntPtr m_ReportedUserId;

		private PlayerReportsCategory m_Category;

		private IntPtr m_Message;

		private IntPtr m_Context;

		public ProductUserId ReporterUserId
		{
			set
			{
				Helper.Set(value, ref this.m_ReporterUserId);
			}
		}

		public ProductUserId ReportedUserId
		{
			set
			{
				Helper.Set(value, ref this.m_ReportedUserId);
			}
		}

		public PlayerReportsCategory Category
		{
			set
			{
				this.m_Category = value;
			}
		}

		public Utf8String Message
		{
			set
			{
				Helper.Set(value, ref this.m_Message);
			}
		}

		public Utf8String Context
		{
			set
			{
				Helper.Set(value, ref this.m_Context);
			}
		}

		public void Set(ref SendPlayerBehaviorReportOptions other)
		{
			this.m_ApiVersion = 2;
			this.ReporterUserId = other.ReporterUserId;
			this.ReportedUserId = other.ReportedUserId;
			this.Category = other.Category;
			this.Message = other.Message;
			this.Context = other.Context;
		}

		public void Set(ref SendPlayerBehaviorReportOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.ReporterUserId = other.Value.ReporterUserId;
				this.ReportedUserId = other.Value.ReportedUserId;
				this.Category = other.Value.Category;
				this.Message = other.Value.Message;
				this.Context = other.Value.Context;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ReporterUserId);
			Helper.Dispose(ref this.m_ReportedUserId);
			Helper.Dispose(ref this.m_Message);
			Helper.Dispose(ref this.m_Context);
		}
	}
}
