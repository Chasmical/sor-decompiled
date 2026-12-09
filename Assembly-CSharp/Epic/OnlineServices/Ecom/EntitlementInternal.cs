using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Ecom
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct EntitlementInternal : IGettable<Entitlement>, ISettable<Entitlement>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_EntitlementName;

		private IntPtr m_EntitlementId;

		private IntPtr m_CatalogItemId;

		private int m_ServerIndex;

		private int m_Redeemed;

		private long m_EndTimestamp;

		public Utf8String EntitlementName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_EntitlementName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_EntitlementName);
			}
		}

		public Utf8String EntitlementId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_EntitlementId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_EntitlementId);
			}
		}

		public Utf8String CatalogItemId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_CatalogItemId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_CatalogItemId);
			}
		}

		public int ServerIndex
		{
			get
			{
				return this.m_ServerIndex;
			}
			set
			{
				this.m_ServerIndex = value;
			}
		}

		public bool Redeemed
		{
			get
			{
				bool flag;
				Helper.Get(this.m_Redeemed, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_Redeemed);
			}
		}

		public long EndTimestamp
		{
			get
			{
				return this.m_EndTimestamp;
			}
			set
			{
				this.m_EndTimestamp = value;
			}
		}

		public void Set(ref Entitlement other)
		{
			this.m_ApiVersion = 2;
			this.EntitlementName = other.EntitlementName;
			this.EntitlementId = other.EntitlementId;
			this.CatalogItemId = other.CatalogItemId;
			this.ServerIndex = other.ServerIndex;
			this.Redeemed = other.Redeemed;
			this.EndTimestamp = other.EndTimestamp;
		}

		public void Set(ref Entitlement? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.EntitlementName = other.Value.EntitlementName;
				this.EntitlementId = other.Value.EntitlementId;
				this.CatalogItemId = other.Value.CatalogItemId;
				this.ServerIndex = other.Value.ServerIndex;
				this.Redeemed = other.Value.Redeemed;
				this.EndTimestamp = other.Value.EndTimestamp;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_EntitlementName);
			Helper.Dispose(ref this.m_EntitlementId);
			Helper.Dispose(ref this.m_CatalogItemId);
		}

		public void Get(out Entitlement output)
		{
			output = default(Entitlement);
			output.Set(ref this);
		}
	}
}
