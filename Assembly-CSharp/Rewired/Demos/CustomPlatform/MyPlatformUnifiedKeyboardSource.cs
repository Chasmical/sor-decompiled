using System;
using Rewired.Platforms.Custom;
using UnityEngine;

namespace Rewired.Demos.CustomPlatform
{
	public class MyPlatformUnifiedKeyboardSource : CustomPlatformUnifiedKeyboardSource
	{
		private static readonly KeyboardKeyCode[] keyCodes = (KeyboardKeyCode[])Enum.GetValues(typeof(KeyboardKeyCode));

		protected override void OnInitialize()
		{
			base.OnInitialize();
			CustomPlatformUnifiedKeyboardSource.KeyPropertyMap keyPropertyMap = new CustomPlatformUnifiedKeyboardSource.KeyPropertyMap();
			keyPropertyMap.Set(new CustomPlatformUnifiedKeyboardSource.KeyPropertyMap.Key
			{
				keyCode = KeyboardKeyCode.A,
				label = "[A]"
			});
			keyPropertyMap.Set(new CustomPlatformUnifiedKeyboardSource.KeyPropertyMap.Key[]
			{
				new CustomPlatformUnifiedKeyboardSource.KeyPropertyMap.Key
				{
					keyCode = KeyboardKeyCode.B,
					label = "[B]"
				},
				new CustomPlatformUnifiedKeyboardSource.KeyPropertyMap.Key
				{
					keyCode = KeyboardKeyCode.C,
					label = "[C]"
				},
				new CustomPlatformUnifiedKeyboardSource.KeyPropertyMap.Key
				{
					keyCode = KeyboardKeyCode.D,
					label = "[D]"
				}
			});
			base.keyPropertyMap = keyPropertyMap;
		}

		protected override void Update()
		{
			for (int i = 0; i < MyPlatformUnifiedKeyboardSource.keyCodes.Length; i++)
			{
				base.SetKeyValue(MyPlatformUnifiedKeyboardSource.keyCodes[i], Input.GetKey((KeyCode)MyPlatformUnifiedKeyboardSource.keyCodes[i]));
			}
		}
	}
}
