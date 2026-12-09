using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.KWS
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QueryAgeGateCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryAgeGateCallbackInfo>, ISettable<QueryAgeGateCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_CountryCode;

		private uint m_AgeOfConsent;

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

		public Utf8String CountryCode
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_CountryCode, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_CountryCode);
			}
		}

		public uint AgeOfConsent
		{
			get
			{
				return this.m_AgeOfConsent;
			}
			set
			{
				this.m_AgeOfConsent = value;
			}
		}

		public void Set(ref QueryAgeGateCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.CountryCode = other.CountryCode;
			this.AgeOfConsent = other.AgeOfConsent;
		}

		public void Set(ref QueryAgeGateCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.CountryCode = other.Value.CountryCode;
				this.AgeOfConsent = other.Value.AgeOfConsent;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_CountryCode);
		}

		public void Get(out QueryAgeGateCallbackInfo output)
		{
			output = default(QueryAgeGateCallbackInfo);
			output.Set(ref this);
		}
	}
}
