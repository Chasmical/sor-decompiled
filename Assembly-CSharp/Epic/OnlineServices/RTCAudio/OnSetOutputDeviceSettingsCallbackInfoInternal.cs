using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAudio
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct OnSetOutputDeviceSettingsCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnSetOutputDeviceSettingsCallbackInfo>, ISettable<OnSetOutputDeviceSettingsCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_RealDeviceId;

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

		public Utf8String RealDeviceId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_RealDeviceId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_RealDeviceId);
			}
		}

		public void Set(ref OnSetOutputDeviceSettingsCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.RealDeviceId = other.RealDeviceId;
		}

		public void Set(ref OnSetOutputDeviceSettingsCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.RealDeviceId = other.Value.RealDeviceId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_RealDeviceId);
		}

		public void Get(out OnSetOutputDeviceSettingsCallbackInfo output)
		{
			output = default(OnSetOutputDeviceSettingsCallbackInfo);
			output.Set(ref this);
		}
	}
}
