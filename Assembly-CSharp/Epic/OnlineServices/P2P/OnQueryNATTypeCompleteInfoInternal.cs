using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct OnQueryNATTypeCompleteInfoInternal : ICallbackInfoInternal, IGettable<OnQueryNATTypeCompleteInfo>, ISettable<OnQueryNATTypeCompleteInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private NATType m_NATType;

		public Result ResultCode
		{
			get
			{
				return this.m_ResultCode;
			}
			set
			{
				this.m_ResultCode = value;
			}
		}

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

		public NATType NATType
		{
			get
			{
				return this.m_NATType;
			}
			set
			{
				this.m_NATType = value;
			}
		}

		public void Set(ref OnQueryNATTypeCompleteInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.NATType = other.NATType;
		}

		public void Set(ref OnQueryNATTypeCompleteInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.NATType = other.Value.NATType;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
		}

		public void Get(out OnQueryNATTypeCompleteInfo output)
		{
			output = default(OnQueryNATTypeCompleteInfo);
			output.Set(ref this);
		}
	}
}
