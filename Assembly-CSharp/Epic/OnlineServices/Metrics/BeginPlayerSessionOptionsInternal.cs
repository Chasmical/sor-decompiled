using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Metrics
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct BeginPlayerSessionOptionsInternal : ISettable<BeginPlayerSessionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private BeginPlayerSessionOptionsAccountIdInternal m_AccountId;

		private IntPtr m_DisplayName;

		private UserControllerType m_ControllerType;

		private IntPtr m_ServerIp;

		private IntPtr m_GameSessionId;

		public BeginPlayerSessionOptionsAccountId AccountId
		{
			set
			{
				Helper.Set<BeginPlayerSessionOptionsAccountId, BeginPlayerSessionOptionsAccountIdInternal>(ref value, ref this.m_AccountId);
			}
		}

		public Utf8String DisplayName
		{
			set
			{
				Helper.Set(value, ref this.m_DisplayName);
			}
		}

		public UserControllerType ControllerType
		{
			set
			{
				this.m_ControllerType = value;
			}
		}

		public Utf8String ServerIp
		{
			set
			{
				Helper.Set(value, ref this.m_ServerIp);
			}
		}

		public Utf8String GameSessionId
		{
			set
			{
				Helper.Set(value, ref this.m_GameSessionId);
			}
		}

		public void Set(ref BeginPlayerSessionOptions other)
		{
			this.m_ApiVersion = 1;
			this.AccountId = other.AccountId;
			this.DisplayName = other.DisplayName;
			this.ControllerType = other.ControllerType;
			this.ServerIp = other.ServerIp;
			this.GameSessionId = other.GameSessionId;
		}

		public void Set(ref BeginPlayerSessionOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.AccountId = other.Value.AccountId;
				this.DisplayName = other.Value.DisplayName;
				this.ControllerType = other.Value.ControllerType;
				this.ServerIp = other.Value.ServerIp;
				this.GameSessionId = other.Value.GameSessionId;
			}
		}

		public void Dispose()
		{
			Helper.Dispose<BeginPlayerSessionOptionsAccountIdInternal>(ref this.m_AccountId);
			Helper.Dispose(ref this.m_DisplayName);
			Helper.Dispose(ref this.m_ServerIp);
			Helper.Dispose(ref this.m_GameSessionId);
		}
	}
}
