using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.UI
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct AcknowledgeEventIdOptionsInternal : ISettable<AcknowledgeEventIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private ulong m_UiEventId;

		private Result m_Result;

		public ulong UiEventId
		{
			set
			{
				this.m_UiEventId = value;
			}
		}

		public Result Result
		{
			set
			{
				this.m_Result = value;
			}
		}

		public void Set(ref AcknowledgeEventIdOptions other)
		{
			this.m_ApiVersion = 1;
			this.UiEventId = other.UiEventId;
			this.Result = other.Result;
		}

		public void Set(ref AcknowledgeEventIdOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.UiEventId = other.Value.UiEventId;
				this.Result = other.Value.Result;
			}
		}

		public void Dispose()
		{
		}
	}
}
