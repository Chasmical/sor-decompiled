using System;

namespace Epic.OnlineServices.UI
{
	public struct ReportInputStateOptions
	{
		public InputStateButtonFlags ButtonDownFlags { readonly get; set; }

		public bool AcceptIsFaceButtonRight { readonly get; set; }

		public bool MouseButtonDown { readonly get; set; }

		public uint MousePosX { readonly get; set; }

		public uint MousePosY { readonly get; set; }

		public uint GamepadIndex { readonly get; set; }

		public float LeftStickX { readonly get; set; }

		public float LeftStickY { readonly get; set; }

		public float RightStickX { readonly get; set; }

		public float RightStickY { readonly get; set; }

		public float LeftTrigger { readonly get; set; }

		public float RightTrigger { readonly get; set; }
	}
}
