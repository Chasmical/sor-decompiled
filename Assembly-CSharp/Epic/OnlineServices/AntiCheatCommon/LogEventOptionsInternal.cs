using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LogEventOptionsInternal : ISettable<LogEventOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ClientHandle;

		private uint m_EventId;

		private uint m_ParamsCount;

		private IntPtr m_Params;

		public IntPtr ClientHandle
		{
			set
			{
				this.m_ClientHandle = value;
			}
		}

		public uint EventId
		{
			set
			{
				this.m_EventId = value;
			}
		}

		public LogEventParamPair[] Params
		{
			set
			{
				Helper.Set<LogEventParamPair, LogEventParamPairInternal>(ref value, ref this.m_Params, out this.m_ParamsCount);
			}
		}

		public void Set(ref LogEventOptions other)
		{
			this.m_ApiVersion = 1;
			this.ClientHandle = other.ClientHandle;
			this.EventId = other.EventId;
			this.Params = other.Params;
		}

		public void Set(ref LogEventOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.ClientHandle = other.Value.ClientHandle;
				this.EventId = other.Value.EventId;
				this.Params = other.Value.Params;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientHandle);
			Helper.Dispose(ref this.m_Params);
		}
	}
}
