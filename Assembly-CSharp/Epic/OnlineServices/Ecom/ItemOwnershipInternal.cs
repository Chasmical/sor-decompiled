using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct ItemOwnershipInternal : IGettable<ItemOwnership>, ISettable<ItemOwnership>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Id;

		private OwnershipStatus m_OwnershipStatus;

		public Utf8String Id
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Id, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Id);
			}
		}

		public OwnershipStatus OwnershipStatus
		{
			get
			{
				return this.m_OwnershipStatus;
			}
			set
			{
				this.m_OwnershipStatus = value;
			}
		}

		public void Set(ref ItemOwnership other)
		{
			this.m_ApiVersion = 1;
			this.Id = other.Id;
			this.OwnershipStatus = other.OwnershipStatus;
		}

		public void Set(ref ItemOwnership? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Id = other.Value.Id;
				this.OwnershipStatus = other.Value.OwnershipStatus;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Id);
		}

		public void Get(out ItemOwnership output)
		{
			output = default(ItemOwnership);
			output.Set(ref this);
		}
	}
}
