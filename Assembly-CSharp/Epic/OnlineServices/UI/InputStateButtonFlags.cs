using System;

namespace Epic.OnlineServices.UI
{
	[Flags]
	public enum InputStateButtonFlags
	{
		None = 0,
		DPadLeft = 1,
		DPadRight = 2,
		DPadDown = 4,
		DPadUp = 8,
		FaceButtonLeft = 16,
		FaceButtonRight = 32,
		FaceButtonBottom = 64,
		FaceButtonTop = 128,
		LeftShoulder = 256,
		RightShoulder = 512,
		LeftTrigger = 1024,
		RightTrigger = 2048,
		SpecialLeft = 4096,
		SpecialRight = 8192,
		LeftThumbstick = 16384,
		RightThumbstick = 32768
	}
}
