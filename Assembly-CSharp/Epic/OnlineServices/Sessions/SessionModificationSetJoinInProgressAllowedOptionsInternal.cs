using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SessionModificationSetJoinInProgressAllowedOptionsInternal : ISettable<SessionModificationSetJoinInProgressAllowedOptions>, IDisposable
	{
		private int m_ApiVersion;

		private int m_AllowJoinInProgress;

		public bool AllowJoinInProgress
		{
			set
			{
				Helper.Set(value, ref this.m_AllowJoinInProgress);
			}
		}

		public void Set(ref SessionModificationSetJoinInProgressAllowedOptions other)
		{
			this.m_ApiVersion = 1;
			this.AllowJoinInProgress = other.AllowJoinInProgress;
		}

		public void Set(ref SessionModificationSetJoinInProgressAllowedOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.AllowJoinInProgress = other.Value.AllowJoinInProgress;
			}
		}

		public void Dispose()
		{
		}
	}
}
