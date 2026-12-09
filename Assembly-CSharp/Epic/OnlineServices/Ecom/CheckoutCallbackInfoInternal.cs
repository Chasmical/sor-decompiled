using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct CheckoutCallbackInfoInternal : ICallbackInfoInternal, IGettable<CheckoutCallbackInfo>, ISettable<CheckoutCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_TransactionId;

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

		public EpicAccountId LocalUserId
		{
			get
			{
				EpicAccountId epicAccountId;
				Helper.Get<EpicAccountId>(this.m_LocalUserId, out epicAccountId);
				return epicAccountId;
			}
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public Utf8String TransactionId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_TransactionId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_TransactionId);
			}
		}

		public void Set(ref CheckoutCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.TransactionId = other.TransactionId;
		}

		public void Set(ref CheckoutCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.LocalUserId = other.Value.LocalUserId;
				this.TransactionId = other.Value.TransactionId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_TransactionId);
		}

		public void Get(out CheckoutCallbackInfo output)
		{
			output = default(CheckoutCallbackInfo);
			output.Set(ref this);
		}
	}
}
