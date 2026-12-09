using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.UI
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct MemoryMonitorCallbackInfoInternal : ICallbackInfoInternal, IGettable<MemoryMonitorCallbackInfo>, ISettable<MemoryMonitorCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_SystemMemoryMonitorReport;

		public object ClientData
		{
			get
			{
				object obj;
				Helper.Get(this.m_ClientData, out obj);
				return obj;
			}
			set
			{
				Helper.Set(value, ref this.m_ClientData);
			}
		}

		public IntPtr ClientDataAddress
		{
			get
			{
				return this.m_ClientData;
			}
		}

		public IntPtr SystemMemoryMonitorReport
		{
			get
			{
				return this.m_SystemMemoryMonitorReport;
			}
			set
			{
				this.m_SystemMemoryMonitorReport = value;
			}
		}

		public void Set(ref MemoryMonitorCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.SystemMemoryMonitorReport = other.SystemMemoryMonitorReport;
		}

		public void Set(ref MemoryMonitorCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.SystemMemoryMonitorReport = other.Value.SystemMemoryMonitorReport;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_SystemMemoryMonitorReport);
		}

		public void Get(out MemoryMonitorCallbackInfo output)
		{
			output = default(MemoryMonitorCallbackInfo);
			output.Set(ref this);
		}
	}
}
