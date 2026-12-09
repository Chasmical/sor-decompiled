using System;
using System.Collections.Generic;
using Rewired.Interfaces;
using Rewired.Platforms.Custom;

namespace Rewired.Demos.CustomPlatform
{
	public sealed class MyPlatformInputSource : CustomPlatformInputSource
	{
		private UnityInputJoystickSource _joystickInputSource = new UnityInputJoystickSource();

		private bool _initialized;

		private bool _disposed;

		public override bool isReady
		{
			get
			{
				return this._initialized;
			}
		}

		public MyPlatformInputSource(CustomPlatformConfigVars configVars)
			: base(configVars, new CustomPlatformInputSource.InitOptions
			{
				unifiedKeyboardSource = new MyPlatformUnifiedKeyboardSource(),
				unifiedMouseSource = new MyPlatformUnifiedMouseSource()
			})
		{
		}

		protected override void OnInitialize()
		{
			base.OnInitialize();
			this._initialized = true;
			this.MonitorDeviceChanges();
		}

		public override void Update()
		{
			this._joystickInputSource.Update();
			this.MonitorDeviceChanges();
		}

		private void MonitorDeviceChanges()
		{
			IList<CustomInputSource.Joystick> joysticks = base.GetJoysticks();
			IList<UnityInputJoystickSource.Joystick> joysticks2 = this._joystickInputSource.GetJoysticks();
			for (int i = joysticks.Count - 1; i >= 0; i--)
			{
				MyPlatformInputSource.Joystick joystick = joysticks[i] as MyPlatformInputSource.Joystick;
				if (!MyPlatformInputSource.ContainsSystemJoystickBySystemId(joysticks2, joystick.sourceJoystick.systemId))
				{
					base.RemoveJoystick(joystick);
				}
			}
			for (int j = 0; j < joysticks2.Count; j++)
			{
				UnityInputJoystickSource.Joystick joystick2 = joysticks2[j];
				if (!MyPlatformInputSource.ContainsJoystickBySystemId(joysticks, joystick2.systemId))
				{
					MyPlatformInputSource.Joystick joystick3 = new MyPlatformInputSource.Joystick(joystick2);
					if (joystick2.vibrationMotorCount > 0)
					{
						joystick3.extension = new MyPlatformControllerExtension(joystick3);
					}
					base.AddJoystick(joystick3);
				}
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (this._disposed)
			{
				return;
			}
			this._disposed = true;
			base.Dispose(disposing);
		}

		private static bool ContainsJoystickBySystemId(IList<CustomInputSource.Joystick> joysticks, long systemId)
		{
			for (int i = 0; i < joysticks.Count; i++)
			{
				long? systemId2 = joysticks[i].systemId;
				if ((systemId2.GetValueOrDefault() == systemId) & (systemId2 != null))
				{
					return true;
				}
			}
			return false;
		}

		private static bool ContainsSystemJoystickBySystemId(IList<UnityInputJoystickSource.Joystick> systemJoysticks, long systemId)
		{
			for (int i = 0; i < systemJoysticks.Count; i++)
			{
				if (systemJoysticks[i].systemId == systemId)
				{
					return true;
				}
			}
			return false;
		}

		public new sealed class Joystick : CustomPlatformInputSource.Joystick, IControllerVibrator
		{
			private UnityInputJoystickSource.Joystick _sourceJoystick;

			public UnityInputJoystickSource.Joystick sourceJoystick
			{
				get
				{
					return this._sourceJoystick;
				}
			}

			public Joystick(UnityInputJoystickSource.Joystick sourceJoystick)
				: base(sourceJoystick.deviceName, sourceJoystick.systemId, sourceJoystick.axisCount, sourceJoystick.buttonCount)
			{
				if (sourceJoystick == null)
				{
					throw new ArgumentNullException("sourceJoystick");
				}
				this._sourceJoystick = sourceJoystick;
				base.customIdentifier = this._sourceJoystick.identifier;
				base.deviceInstanceGuid = sourceJoystick.deviceInstanceGuid;
			}

			public override void Update()
			{
				for (int i = 0; i < base.buttonCount; i++)
				{
					this.SetButtonValue(i, this.sourceJoystick.GetButtonValue(i));
				}
				for (int j = 0; j < base.axisCount; j++)
				{
					this.SetAxisValue(j, this.sourceJoystick.GetAxisValue(j));
				}
			}

			public int vibrationMotorCount
			{
				get
				{
					return this._sourceJoystick.vibrationMotorCount;
				}
			}

			public void SetVibration(int motorIndex, float motorLevel)
			{
				this._sourceJoystick.SetVibration(motorIndex, motorLevel);
			}

			public void SetVibration(int motorIndex, float motorLevel, float duration)
			{
				this._sourceJoystick.SetVibration(motorIndex, motorLevel, duration);
			}

			public void SetVibration(int motorIndex, float motorLevel, bool stopOtherMotors)
			{
				this._sourceJoystick.SetVibration(motorIndex, motorLevel, stopOtherMotors);
			}

			public void SetVibration(int motorIndex, float motorLevel, float duration, bool stopOtherMotors)
			{
				this._sourceJoystick.SetVibration(motorIndex, motorLevel, duration, stopOtherMotors);
			}

			public float GetVibration(int motorIndex)
			{
				return this._sourceJoystick.GetVibration(motorIndex);
			}

			public void StopVibration()
			{
				this._sourceJoystick.StopVibration();
			}
		}
	}
}
