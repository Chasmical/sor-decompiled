using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SetClientDetailsOptionsInternal : ISettable<SetClientDetailsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ClientHandle;

		private AntiCheatCommonClientFlags m_ClientFlags;

		private AntiCheatCommonClientInput m_ClientInputMethod;

		public IntPtr ClientHandle
		{
			set
			{
				this.m_ClientHandle = value;
			}
		}

		public AntiCheatCommonClientFlags ClientFlags
		{
			set
			{
				this.m_ClientFlags = value;
			}
		}

		public AntiCheatCommonClientInput ClientInputMethod
		{
			set
			{
				this.m_ClientInputMethod = value;
			}
		}

		public void Set(ref SetClientDetailsOptions other)
		{
			this.m_ApiVersion = 1;
			this.ClientHandle = other.ClientHandle;
			this.ClientFlags = other.ClientFlags;
			this.ClientInputMethod = other.ClientInputMethod;
		}

		public void Set(ref SetClientDetailsOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.ClientHandle = other.Value.ClientHandle;
				this.ClientFlags = other.Value.ClientFlags;
				this.ClientInputMethod = other.Value.ClientInputMethod;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientHandle);
		}
	}
}
