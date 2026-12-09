using System;

namespace Epic.OnlineServices.UI
{
	public struct MemoryMonitorCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public IntPtr SystemMemoryMonitorReport { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref MemoryMonitorCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.SystemMemoryMonitorReport = other.SystemMemoryMonitorReport;
		}
	}
}
