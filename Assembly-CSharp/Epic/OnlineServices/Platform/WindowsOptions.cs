using System;
using Epic.OnlineServices.IntegratedPlatform;

namespace Epic.OnlineServices.Platform
{
	public struct WindowsOptions
	{
		public IntPtr Reserved { readonly get; set; }

		public Utf8String ProductId { readonly get; set; }

		public Utf8String SandboxId { readonly get; set; }

		public ClientCredentials ClientCredentials { readonly get; set; }

		public bool IsServer { readonly get; set; }

		public Utf8String EncryptionKey { readonly get; set; }

		public Utf8String OverrideCountryCode { readonly get; set; }

		public Utf8String OverrideLocaleCode { readonly get; set; }

		public Utf8String DeploymentId { readonly get; set; }

		public PlatformFlags Flags { readonly get; set; }

		public Utf8String CacheDirectory { readonly get; set; }

		public uint TickBudgetInMilliseconds { readonly get; set; }

		public WindowsRTCOptions? RTCOptions { readonly get; set; }

		public IntegratedPlatformOptionsContainer IntegratedPlatformOptionsContainerHandle { readonly get; set; }

		public IntPtr SystemSpecificOptions { readonly get; set; }

		public double? TaskNetworkTimeoutSeconds { readonly get; set; }
	}
}
