using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct OnClientActionRequiredCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnClientActionRequiredCallbackInfo>, ISettable<OnClientActionRequiredCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_ClientHandle;

		private AntiCheatCommonClientAction m_ClientAction;

		private AntiCheatCommonClientActionReason m_ActionReasonCode;

		private IntPtr m_ActionReasonDetailsString;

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

		public IntPtr ClientHandle
		{
			get
			{
				return this.m_ClientHandle;
			}
			set
			{
				this.m_ClientHandle = value;
			}
		}

		public AntiCheatCommonClientAction ClientAction
		{
			get
			{
				return this.m_ClientAction;
			}
			set
			{
				this.m_ClientAction = value;
			}
		}

		public AntiCheatCommonClientActionReason ActionReasonCode
		{
			get
			{
				return this.m_ActionReasonCode;
			}
			set
			{
				this.m_ActionReasonCode = value;
			}
		}

		public Utf8String ActionReasonDetailsString
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ActionReasonDetailsString, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ActionReasonDetailsString);
			}
		}

		public void Set(ref OnClientActionRequiredCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.ClientHandle = other.ClientHandle;
			this.ClientAction = other.ClientAction;
			this.ActionReasonCode = other.ActionReasonCode;
			this.ActionReasonDetailsString = other.ActionReasonDetailsString;
		}

		public void Set(ref OnClientActionRequiredCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.ClientHandle = other.Value.ClientHandle;
				this.ClientAction = other.Value.ClientAction;
				this.ActionReasonCode = other.Value.ActionReasonCode;
				this.ActionReasonDetailsString = other.Value.ActionReasonDetailsString;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_ClientHandle);
			Helper.Dispose(ref this.m_ActionReasonDetailsString);
		}

		public void Get(out OnClientActionRequiredCallbackInfo output)
		{
			output = default(OnClientActionRequiredCallbackInfo);
			output.Set(ref this);
		}
	}
}
