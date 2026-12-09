using System;
using System.Runtime.InteropServices;
using Epic.OnlineServices.IntegratedPlatform;

namespace Epic.OnlineServices.Platform
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct WindowsOptionsInternal : ISettable<WindowsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Reserved;

		private IntPtr m_ProductId;

		private IntPtr m_SandboxId;

		private ClientCredentialsInternal m_ClientCredentials;

		private int m_IsServer;

		private IntPtr m_EncryptionKey;

		private IntPtr m_OverrideCountryCode;

		private IntPtr m_OverrideLocaleCode;

		private IntPtr m_DeploymentId;

		private PlatformFlags m_Flags;

		private IntPtr m_CacheDirectory;

		private uint m_TickBudgetInMilliseconds;

		private IntPtr m_RTCOptions;

		private IntPtr m_IntegratedPlatformOptionsContainerHandle;

		private IntPtr m_SystemSpecificOptions;

		private IntPtr m_TaskNetworkTimeoutSeconds;

		public IntPtr Reserved
		{
			set
			{
				this.m_Reserved = value;
			}
		}

		public Utf8String ProductId
		{
			set
			{
				Helper.Set(value, ref this.m_ProductId);
			}
		}

		public Utf8String SandboxId
		{
			set
			{
				Helper.Set(value, ref this.m_SandboxId);
			}
		}

		public ClientCredentials ClientCredentials
		{
			set
			{
				Helper.Set<ClientCredentials, ClientCredentialsInternal>(ref value, ref this.m_ClientCredentials);
			}
		}

		public bool IsServer
		{
			set
			{
				Helper.Set(value, ref this.m_IsServer);
			}
		}

		public Utf8String EncryptionKey
		{
			set
			{
				Helper.Set(value, ref this.m_EncryptionKey);
			}
		}

		public Utf8String OverrideCountryCode
		{
			set
			{
				Helper.Set(value, ref this.m_OverrideCountryCode);
			}
		}

		public Utf8String OverrideLocaleCode
		{
			set
			{
				Helper.Set(value, ref this.m_OverrideLocaleCode);
			}
		}

		public Utf8String DeploymentId
		{
			set
			{
				Helper.Set(value, ref this.m_DeploymentId);
			}
		}

		public PlatformFlags Flags
		{
			set
			{
				this.m_Flags = value;
			}
		}

		public Utf8String CacheDirectory
		{
			set
			{
				Helper.Set(value, ref this.m_CacheDirectory);
			}
		}

		public uint TickBudgetInMilliseconds
		{
			set
			{
				this.m_TickBudgetInMilliseconds = value;
			}
		}

		public WindowsRTCOptions? RTCOptions
		{
			set
			{
				Helper.Set<WindowsRTCOptions, WindowsRTCOptionsInternal>(ref value, ref this.m_RTCOptions);
			}
		}

		public IntegratedPlatformOptionsContainer IntegratedPlatformOptionsContainerHandle
		{
			set
			{
				Helper.Set(value, ref this.m_IntegratedPlatformOptionsContainerHandle);
			}
		}

		public IntPtr SystemSpecificOptions
		{
			set
			{
				this.m_SystemSpecificOptions = value;
			}
		}

		public double? TaskNetworkTimeoutSeconds
		{
			set
			{
				Helper.Set<double>(value, ref this.m_TaskNetworkTimeoutSeconds);
			}
		}

		public void Set(ref WindowsOptions other)
		{
			this.m_ApiVersion = 14;
			this.Reserved = other.Reserved;
			this.ProductId = other.ProductId;
			this.SandboxId = other.SandboxId;
			this.ClientCredentials = other.ClientCredentials;
			this.IsServer = other.IsServer;
			this.EncryptionKey = other.EncryptionKey;
			this.OverrideCountryCode = other.OverrideCountryCode;
			this.OverrideLocaleCode = other.OverrideLocaleCode;
			this.DeploymentId = other.DeploymentId;
			this.Flags = other.Flags;
			this.CacheDirectory = other.CacheDirectory;
			this.TickBudgetInMilliseconds = other.TickBudgetInMilliseconds;
			this.RTCOptions = other.RTCOptions;
			this.IntegratedPlatformOptionsContainerHandle = other.IntegratedPlatformOptionsContainerHandle;
			this.SystemSpecificOptions = other.SystemSpecificOptions;
			this.TaskNetworkTimeoutSeconds = other.TaskNetworkTimeoutSeconds;
		}

		public void Set(ref WindowsOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 14;
				this.Reserved = other.Value.Reserved;
				this.ProductId = other.Value.ProductId;
				this.SandboxId = other.Value.SandboxId;
				this.ClientCredentials = other.Value.ClientCredentials;
				this.IsServer = other.Value.IsServer;
				this.EncryptionKey = other.Value.EncryptionKey;
				this.OverrideCountryCode = other.Value.OverrideCountryCode;
				this.OverrideLocaleCode = other.Value.OverrideLocaleCode;
				this.DeploymentId = other.Value.DeploymentId;
				this.Flags = other.Value.Flags;
				this.CacheDirectory = other.Value.CacheDirectory;
				this.TickBudgetInMilliseconds = other.Value.TickBudgetInMilliseconds;
				this.RTCOptions = other.Value.RTCOptions;
				this.IntegratedPlatformOptionsContainerHandle = other.Value.IntegratedPlatformOptionsContainerHandle;
				this.SystemSpecificOptions = other.Value.SystemSpecificOptions;
				this.TaskNetworkTimeoutSeconds = other.Value.TaskNetworkTimeoutSeconds;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Reserved);
			Helper.Dispose(ref this.m_ProductId);
			Helper.Dispose(ref this.m_SandboxId);
			Helper.Dispose<ClientCredentialsInternal>(ref this.m_ClientCredentials);
			Helper.Dispose(ref this.m_EncryptionKey);
			Helper.Dispose(ref this.m_OverrideCountryCode);
			Helper.Dispose(ref this.m_OverrideLocaleCode);
			Helper.Dispose(ref this.m_DeploymentId);
			Helper.Dispose(ref this.m_CacheDirectory);
			Helper.Dispose(ref this.m_RTCOptions);
			Helper.Dispose(ref this.m_IntegratedPlatformOptionsContainerHandle);
			Helper.Dispose(ref this.m_SystemSpecificOptions);
			Helper.Dispose(ref this.m_TaskNetworkTimeoutSeconds);
		}
	}
}
