using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatServer
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SetClientNetworkStateOptionsInternal : ISettable<SetClientNetworkStateOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ClientHandle;

		private int m_IsNetworkActive;

		public IntPtr ClientHandle
		{
			set
			{
				this.m_ClientHandle = value;
			}
		}

		public bool IsNetworkActive
		{
			set
			{
				Helper.Set(value, ref this.m_IsNetworkActive);
			}
		}

		public void Set(ref SetClientNetworkStateOptions other)
		{
			this.m_ApiVersion = 1;
			this.ClientHandle = other.ClientHandle;
			this.IsNetworkActive = other.IsNetworkActive;
		}

		public void Set(ref SetClientNetworkStateOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.ClientHandle = other.Value.ClientHandle;
				this.IsNetworkActive = other.Value.IsNetworkActive;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientHandle);
		}
	}
}
