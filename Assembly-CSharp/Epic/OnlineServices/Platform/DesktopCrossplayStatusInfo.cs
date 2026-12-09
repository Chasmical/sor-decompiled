using System;

namespace Epic.OnlineServices.Platform
{
	public struct DesktopCrossplayStatusInfo
	{
		public DesktopCrossplayStatus Status { readonly get; set; }

		public int ServiceInitResult { readonly get; set; }

		internal void Set(ref DesktopCrossplayStatusInfoInternal other)
		{
			this.Status = other.Status;
			this.ServiceInitResult = other.ServiceInitResult;
		}
	}
}
