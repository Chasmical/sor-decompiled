using System;
using Rewired.Platforms.Custom;
using UnityEngine;

namespace Rewired.Demos.CustomPlatform
{
	public sealed class CustomPlatformManager : MonoBehaviour, ICustomPlatformInitializer
	{
		public CustomPlatformHardwareJoystickMapProvider mapProvider;

		public CustomPlatformInitOptions GetCustomPlatformInitOptions()
		{
			CustomPlatformInitOptions customPlatformInitOptions = new CustomPlatformInitOptions();
			customPlatformInitOptions.platformId = 0;
			customPlatformInitOptions.platformIdentifierString = "MyPlatform";
			customPlatformInitOptions.hardwareJoystickMapCustomPlatformMapProvider = this.mapProvider;
			CustomPlatformConfigVars customPlatformConfigVars = new CustomPlatformConfigVars
			{
				ignoreInputWhenAppNotInFocus = true,
				useNativeKeyboard = true,
				useNativeMouse = true
			};
			customPlatformInitOptions.inputSource = new MyPlatformInputSource(customPlatformConfigVars);
			return customPlatformInitOptions;
		}
	}
}
