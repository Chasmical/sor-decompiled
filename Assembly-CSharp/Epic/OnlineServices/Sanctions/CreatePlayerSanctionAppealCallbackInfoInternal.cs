using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sanctions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CreatePlayerSanctionAppealCallbackInfoInternal : ICallbackInfoInternal, IGettable<CreatePlayerSanctionAppealCallbackInfo>, ISettable<CreatePlayerSanctionAppealCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_ReferenceId;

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

		public Utf8String ReferenceId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ReferenceId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ReferenceId);
			}
		}

		public void Set(ref CreatePlayerSanctionAppealCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.ReferenceId = other.ReferenceId;
		}

		public void Set(ref CreatePlayerSanctionAppealCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.ReferenceId = other.Value.ReferenceId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_ReferenceId);
		}

		public void Get(out CreatePlayerSanctionAppealCallbackInfo output)
		{
			output = default(CreatePlayerSanctionAppealCallbackInfo);
			output.Set(ref this);
		}
	}
}
