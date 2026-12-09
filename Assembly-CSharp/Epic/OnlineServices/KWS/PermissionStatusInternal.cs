using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.KWS
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct PermissionStatusInternal : IGettable<PermissionStatus>, ISettable<PermissionStatus>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Name;

		private KWSPermissionStatus m_Status;

		public Utf8String Name
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Name, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Name);
			}
		}

		public KWSPermissionStatus Status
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

		public void Set(ref PermissionStatus other)
		{
			this.m_ApiVersion = 1;
			this.Name = other.Name;
			this.Status = other.Status;
		}

		public void Set(ref PermissionStatus? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Name = other.Value.Name;
				this.Status = other.Value.Status;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Name);
		}

		public void Get(out PermissionStatus output)
		{
			output = default(PermissionStatus);
			output.Set(ref this);
		}
	}
}
