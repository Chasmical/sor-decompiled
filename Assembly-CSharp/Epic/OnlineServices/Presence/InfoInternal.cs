using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Presence
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct InfoInternal : IGettable<Info>, ISettable<Info>, IDisposable
	{
		private int m_ApiVersion;

		private Status m_Status;

		private IntPtr m_UserId;

		private IntPtr m_ProductId;

		private IntPtr m_ProductVersion;

		private IntPtr m_Platform;

		private IntPtr m_RichText;

		private int m_RecordsCount;

		private IntPtr m_Records;

		private IntPtr m_ProductName;

		private IntPtr m_IntegratedPlatform;

		public Status Status
		{
			get
			{
				return this.m_Status;
			}
			set
			{
				this.m_Status = value;
			}
		}

		public EpicAccountId UserId
		{
			get
			{
				EpicAccountId epicAccountId;
				Helper.Get<EpicAccountId>(this.m_UserId, out epicAccountId);
				return epicAccountId;
			}
			set
			{
				Helper.Set(value, ref this.m_UserId);
			}
		}

		public Utf8String ProductId
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ProductId, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ProductId);
			}
		}

		public Utf8String ProductVersion
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ProductVersion, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ProductVersion);
			}
		}

		public Utf8String Platform
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Platform, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Platform);
			}
		}

		public Utf8String RichText
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_RichText, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_RichText);
			}
		}

		public DataRecord[] Records
		{
			get
			{
				DataRecord[] array;
				Helper.Get<DataRecordInternal, DataRecord>(this.m_Records, out array, this.m_RecordsCount);
				return array;
			}
			set
			{
				Helper.Set<DataRecord, DataRecordInternal>(ref value, ref this.m_Records, out this.m_RecordsCount);
			}
		}

		public Utf8String ProductName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ProductName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ProductName);
			}
		}

		public Utf8String IntegratedPlatform
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_IntegratedPlatform, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_IntegratedPlatform);
			}
		}

		public void Set(ref Info other)
		{
			this.m_ApiVersion = 3;
			this.Status = other.Status;
			this.UserId = other.UserId;
			this.ProductId = other.ProductId;
			this.ProductVersion = other.ProductVersion;
			this.Platform = other.Platform;
			this.RichText = other.RichText;
			this.Records = other.Records;
			this.ProductName = other.ProductName;
			this.IntegratedPlatform = other.IntegratedPlatform;
		}

		public void Set(ref Info? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.Status = other.Value.Status;
				this.UserId = other.Value.UserId;
				this.ProductId = other.Value.ProductId;
				this.ProductVersion = other.Value.ProductVersion;
				this.Platform = other.Value.Platform;
				this.RichText = other.Value.RichText;
				this.Records = other.Value.Records;
				this.ProductName = other.Value.ProductName;
				this.IntegratedPlatform = other.Value.IntegratedPlatform;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_UserId);
			Helper.Dispose(ref this.m_ProductId);
			Helper.Dispose(ref this.m_ProductVersion);
			Helper.Dispose(ref this.m_Platform);
			Helper.Dispose(ref this.m_RichText);
			Helper.Dispose(ref this.m_Records);
			Helper.Dispose(ref this.m_ProductName);
			Helper.Dispose(ref this.m_IntegratedPlatform);
		}

		public void Get(out Info output)
		{
			output = default(Info);
			output.Set(ref this);
		}
	}
}
