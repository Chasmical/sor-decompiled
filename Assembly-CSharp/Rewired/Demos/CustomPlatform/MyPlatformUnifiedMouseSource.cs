using System;
using Rewired.Platforms.Custom;
using UnityEngine;

namespace Rewired.Demos.CustomPlatform
{
	public class MyPlatformUnifiedMouseSource : CustomPlatformUnifiedMouseSource
	{
		public override Vector2 mousePosition
		{
			get
			{
				return Input.mousePosition;
			}
		}

		protected override void Update()
		{
			base.SetAxisValue(0, Input.GetAxis("MouseAxis1"));
			base.SetAxisValue(1, Input.GetAxis("MouseAxis2"));
			base.SetAxisValue(2, Input.GetAxis("MouseAxis3"));
			base.SetButtonValue(0, Input.GetButton("MouseButton0"));
			base.SetButtonValue(1, Input.GetButton("MouseButton1"));
			base.SetButtonValue(2, Input.GetButton("MouseButton2"));
			base.SetButtonValue(3, Input.GetButton("MouseButton3"));
			base.SetButtonValue(4, Input.GetButton("MouseButton4"));
			base.SetButtonValue(5, Input.GetButton("MouseButton5"));
			base.SetButtonValue(6, Input.GetButton("MouseButton6"));
		}
	}
}
