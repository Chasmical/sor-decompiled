using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SandboxIdItemOwnershipInternal : IGettable<SandboxIdItemOwnership>, ISettable<SandboxIdItemOwnership>, IDisposable
	{
		private IntPtr m_SandboxId;

		private IntPtr m_OwnedCatalogItemIds;

		private uint m_OwnedCatalogItemIdsCount;

		public Utf8String SandboxId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_SandboxId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_SandboxId);
			}
		}

		public Utf8String[] OwnedCatalogItemIds
		{
			get
			{
				Utf8String[] array;
				Helper.Get<Utf8String>(this.m_OwnedCatalogItemIds, out array, this.m_OwnedCatalogItemIdsCount);
				return array;
			}
			set
			{
				Helper.Set<Utf8String>(value, ref this.m_OwnedCatalogItemIds, out this.m_OwnedCatalogItemIdsCount);
			}
		}

		public void Set(ref SandboxIdItemOwnership other)
		{
			this.SandboxId = other.SandboxId;
			this.OwnedCatalogItemIds = other.OwnedCatalogItemIds;
		}

		public void Set(ref SandboxIdItemOwnership? other)
		{
			if (other != null)
			{
				this.SandboxId = other.Value.SandboxId;
				this.OwnedCatalogItemIds = other.Value.OwnedCatalogItemIds;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_SandboxId);
			Helper.Dispose(ref this.m_OwnedCatalogItemIds);
		}

		public void Get(out SandboxIdItemOwnership output)
		{
			output = default(SandboxIdItemOwnership);
			output.Set(ref this);
		}
	}
}
