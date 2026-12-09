using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QueryOwnershipTokenCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryOwnershipTokenCallbackInfo>, ISettable<QueryOwnershipTokenCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_OwnershipToken;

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

		public Utf8String OwnershipToken
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_OwnershipToken, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_OwnershipToken);
			}
		}

		public void Set(ref QueryOwnershipTokenCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.OwnershipToken = other.OwnershipToken;
		}

		public void Set(ref QueryOwnershipTokenCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.LocalUserId = other.Value.LocalUserId;
				this.OwnershipToken = other.Value.OwnershipToken;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_OwnershipToken);
		}

		public void Get(out QueryOwnershipTokenCallbackInfo output)
		{
			output = default(QueryOwnershipTokenCallbackInfo);
			output.Set(ref this);
		}
	}
}
