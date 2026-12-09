using System;

namespace Epic.OnlineServices.Reports
{
	public struct SendPlayerBehaviorReportOptions
	{
		public ProductUserId ReporterUserId { readonly get; set; }

		public ProductUserId ReportedUserId { readonly get; set; }

		public PlayerReportsCategory Category { readonly get; set; }

		public Utf8String Message { readonly get; set; }

		public Utf8String Context { readonly get; set; }
	}
}
