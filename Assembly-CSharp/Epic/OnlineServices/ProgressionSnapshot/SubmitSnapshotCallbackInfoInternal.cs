using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SubmitSnapshotCallbackInfoInternal : ICallbackInfoInternal, IGettable<SubmitSnapshotCallbackInfo>, ISettable<SubmitSnapshotCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private uint m_SnapshotId;

		private IntPtr m_ClientData;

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

		public uint SnapshotId
		{
			get
			{
				return this.m_SnapshotId;
			}
			set
			{
				this.m_SnapshotId = value;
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

		public void Set(ref SubmitSnapshotCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.SnapshotId = other.SnapshotId;
			this.ClientData = other.ClientData;
		}

		public void Set(ref SubmitSnapshotCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.SnapshotId = other.Value.SnapshotId;
				this.ClientData = other.Value.ClientData;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
		}

		public void Get(out SubmitSnapshotCallbackInfo output)
		{
			output = default(SubmitSnapshotCallbackInfo);
			output.Set(ref this);
		}
	}
}
