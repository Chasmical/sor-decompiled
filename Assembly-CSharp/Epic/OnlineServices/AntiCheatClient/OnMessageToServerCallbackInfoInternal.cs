using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct OnMessageToServerCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnMessageToServerCallbackInfo>, ISettable<OnMessageToServerCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_MessageData;

		private uint m_MessageDataSizeBytes;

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

		public ArraySegment<byte> MessageData
		{
			get
			{
				ArraySegment<byte> arraySegment;
				Helper.Get(this.m_MessageData, out arraySegment, this.m_MessageDataSizeBytes);
				return arraySegment;
			}
			set
			{
				Helper.Set(value, ref this.m_MessageData, out this.m_MessageDataSizeBytes);
			}
		}

		public void Set(ref OnMessageToServerCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.MessageData = other.MessageData;
		}

		public void Set(ref OnMessageToServerCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.MessageData = other.Value.MessageData;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_MessageData);
		}

		public void Get(out OnMessageToServerCallbackInfo output)
		{
			output = default(OnMessageToServerCallbackInfo);
			output.Set(ref this);
		}
	}
}
