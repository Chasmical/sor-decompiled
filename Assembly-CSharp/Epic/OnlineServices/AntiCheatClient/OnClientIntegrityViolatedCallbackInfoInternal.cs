using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct OnClientIntegrityViolatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnClientIntegrityViolatedCallbackInfo>, ISettable<OnClientIntegrityViolatedCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private AntiCheatClientViolationType m_ViolationType;

		private IntPtr m_ViolationMessage;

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

		public AntiCheatClientViolationType ViolationType
		{
			get
			{
				return this.m_ViolationType;
			}
			set
			{
				this.m_ViolationType = value;
			}
		}

		public Utf8String ViolationMessage
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ViolationMessage, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ViolationMessage);
			}
		}

		public void Set(ref OnClientIntegrityViolatedCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.ViolationType = other.ViolationType;
			this.ViolationMessage = other.ViolationMessage;
		}

		public void Set(ref OnClientIntegrityViolatedCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.ViolationType = other.Value.ViolationType;
				this.ViolationMessage = other.Value.ViolationMessage;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_ViolationMessage);
		}

		public void Get(out OnClientIntegrityViolatedCallbackInfo output)
		{
			output = default(OnClientIntegrityViolatedCallbackInfo);
			output.Set(ref this);
		}
	}
}
