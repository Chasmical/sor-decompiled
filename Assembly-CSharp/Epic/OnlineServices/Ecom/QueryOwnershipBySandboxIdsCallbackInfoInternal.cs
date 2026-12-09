using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QueryOwnershipBySandboxIdsCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryOwnershipBySandboxIdsCallbackInfo>, ISettable<QueryOwnershipBySandboxIdsCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_SandboxIdItemOwnerships;

		private uint m_SandboxIdItemOwnershipsCount;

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

		public SandboxIdItemOwnership[] SandboxIdItemOwnerships
		{
			get
			{
				SandboxIdItemOwnership[] array;
				Helper.Get<SandboxIdItemOwnershipInternal, SandboxIdItemOwnership>(this.m_SandboxIdItemOwnerships, out array, this.m_SandboxIdItemOwnershipsCount);
				return array;
			}
			set
			{
				Helper.Set<SandboxIdItemOwnership, SandboxIdItemOwnershipInternal>(ref value, ref this.m_SandboxIdItemOwnerships, out this.m_SandboxIdItemOwnershipsCount);
			}
		}

		public void Set(ref QueryOwnershipBySandboxIdsCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.SandboxIdItemOwnerships = other.SandboxIdItemOwnerships;
		}

		public void Set(ref QueryOwnershipBySandboxIdsCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.LocalUserId = other.Value.LocalUserId;
				this.SandboxIdItemOwnerships = other.Value.SandboxIdItemOwnerships;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_SandboxIdItemOwnerships);
		}

		public void Get(out QueryOwnershipBySandboxIdsCallbackInfo output)
		{
			output = default(QueryOwnershipBySandboxIdsCallbackInfo);
			output.Set(ref this);
		}
	}
}
