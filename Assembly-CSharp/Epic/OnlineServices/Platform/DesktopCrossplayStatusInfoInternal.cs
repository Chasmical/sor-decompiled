using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Platform
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct DesktopCrossplayStatusInfoInternal : IGettable<DesktopCrossplayStatusInfo>, ISettable<DesktopCrossplayStatusInfo>, IDisposable
	{
		private DesktopCrossplayStatus m_Status;

		private int m_ServiceInitResult;

		public DesktopCrossplayStatus Status
		{
			get
			{
				return this.m_Status;
			}
			set
			{
				this.m_Status = value;
			}
		}

		public int ServiceInitResult
		{
			get
			{
				return this.m_ServiceInitResult;
			}
			set
			{
				this.m_ServiceInitResult = value;
			}
		}

		public void Set(ref DesktopCrossplayStatusInfo other)
		{
			this.Status = other.Status;
			this.ServiceInitResult = other.ServiceInitResult;
		}

		public void Set(ref DesktopCrossplayStatusInfo? other)
		{
			if (other != null)
			{
				this.Status = other.Value.Status;
				this.ServiceInitResult = other.Value.ServiceInitResult;
			}
		}

		public void Dispose()
		{
		}

		public void Get(out DesktopCrossplayStatusInfo output)
		{
			output = default(DesktopCrossplayStatusInfo);
			output.Set(ref this);
		}
	}
}
