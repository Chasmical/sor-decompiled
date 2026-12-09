using System;
using Rewired.ControllerExtensions;
using Rewired.Interfaces;

namespace Rewired.Demos.CustomPlatform
{
	public sealed class MyPlatformControllerExtension : CustomControllerExtension, IControllerVibrator
	{
		public MyPlatformControllerExtension(MyPlatformInputSource.Joystick sourceJoystick)
			: base(new MyPlatformControllerExtension.Source(sourceJoystick))
		{
		}

		private MyPlatformControllerExtension(MyPlatformControllerExtension other)
			: base(other)
		{
		}

		public override Controller.Extension ShallowCopy()
		{
			return new MyPlatformControllerExtension(this);
		}

		public int vibrationMotorCount
		{
			get
			{
				return 2;
			}
		}

		public void SetVibration(int motorIndex, float motorLevel)
		{
			((MyPlatformControllerExtension.Source)base.GetSource()).sourceJoystick.SetVibration(motorIndex, motorLevel);
		}

		public void SetVibration(int motorIndex, float motorLevel, float duration)
		{
			((MyPlatformControllerExtension.Source)base.GetSource()).sourceJoystick.SetVibration(motorIndex, motorLevel, duration);
		}

		public void SetVibration(int motorIndex, float motorLevel, bool stopOtherMotors)
		{
			((MyPlatformControllerExtension.Source)base.GetSource()).sourceJoystick.SetVibration(motorIndex, motorLevel, stopOtherMotors);
		}

		public void SetVibration(int motorIndex, float motorLevel, float duration, bool stopOtherMotors)
		{
			((MyPlatformControllerExtension.Source)base.GetSource()).sourceJoystick.SetVibration(motorIndex, motorLevel, duration, stopOtherMotors);
		}

		public float GetVibration(int motorIndex)
		{
			return ((MyPlatformControllerExtension.Source)base.GetSource()).sourceJoystick.GetVibration(motorIndex);
		}

		public void StopVibration()
		{
			((MyPlatformControllerExtension.Source)base.GetSource()).sourceJoystick.StopVibration();
		}

		private class Source : IControllerExtensionSource
		{
			public readonly MyPlatformInputSource.Joystick sourceJoystick;

			public Source(MyPlatformInputSource.Joystick sourceJoystick)
			{
				this.sourceJoystick = sourceJoystick;
			}
		}
	}
}
