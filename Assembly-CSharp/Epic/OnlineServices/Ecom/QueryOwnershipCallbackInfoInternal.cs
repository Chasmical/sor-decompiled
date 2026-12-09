using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QueryOwnershipCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryOwnershipCallbackInfo>, ISettable<QueryOwnershipCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_ItemOwnership;

		private uint m_ItemOwnershipCount;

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

		public ItemOwnership[] ItemOwnership
		{
			get
			{
				ItemOwnership[] array;
				Helper.Get<ItemOwnershipInternal, ItemOwnership>(this.m_ItemOwnership, out array, this.m_ItemOwnershipCount);
				return array;
			}
			set
			{
				Helper.Set<ItemOwnership, ItemOwnershipInternal>(ref value, ref this.m_ItemOwnership, out this.m_ItemOwnershipCount);
			}
		}

		public void Set(ref QueryOwnershipCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.ItemOwnership = other.ItemOwnership;
		}

		public void Set(ref QueryOwnershipCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.LocalUserId = other.Value.LocalUserId;
				this.ItemOwnership = other.Value.ItemOwnership;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_ItemOwnership);
		}

		public void Get(out QueryOwnershipCallbackInfo output)
		{
			output = default(QueryOwnershipCallbackInfo);
			output.Set(ref this);
		}
	}
}
