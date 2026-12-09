using System;

namespace Epic.OnlineServices.IntegratedPlatform
{
	[Flags]
	public enum IntegratedPlatformManagementFlags
	{
		Disabled = 1,
		LibraryManagedByApplication = 2,
		LibraryManagedBySDK = 4,
		DisablePresenceMirroring = 8,
		DisableSDKManagedSessions = 16,
		PreferEOSIdentity = 32,
		PreferIntegratedIdentity = 64,
		ApplicationManagedIdentityLogin = 128
	}
}
