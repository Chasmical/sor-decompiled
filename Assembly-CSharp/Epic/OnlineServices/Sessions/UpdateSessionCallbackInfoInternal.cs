using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct UpdateSessionCallbackInfoInternal : ICallbackInfoInternal, IGettable<UpdateSessionCallbackInfo>, ISettable<UpdateSessionCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_SessionName;

		private IntPtr m_SessionId;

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

		public Utf8String SessionName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_SessionName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_SessionName);
			}
		}

		public Utf8String SessionId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_SessionId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_SessionId);
			}
		}

		public void Set(ref UpdateSessionCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.SessionName = other.SessionName;
			this.SessionId = other.SessionId;
		}

		public void Set(ref UpdateSessionCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.SessionName = other.Value.SessionName;
				this.SessionId = other.Value.SessionId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_SessionName);
			Helper.Dispose(ref this.m_SessionId);
		}

		public void Get(out UpdateSessionCallbackInfo output)
		{
			output = default(UpdateSessionCallbackInfo);
			output.Set(ref this);
		}
	}
}
