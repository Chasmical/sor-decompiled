using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Rewired.Interfaces;
using UnityEngine;

namespace Rewired.Demos.CustomPlatform
{
	public class UnityInputJoystickSource
	{
		private const float joystickCheckInterval = 1f;

		private static int systemIdCounter;

		private string[] _unityJoysticks = new string[0];

		private double _nextJoystickCheckTime;

		private List<UnityInputJoystickSource.Joystick> _joysticks;

		private ReadOnlyCollection<UnityInputJoystickSource.Joystick> _joysticks_readOnly;

		public UnityInputJoystickSource()
		{
			this._joysticks = new List<UnityInputJoystickSource.Joystick>();
			this._joysticks_readOnly = new ReadOnlyCollection<UnityInputJoystickSource.Joystick>(this._joysticks);
			this.RefreshJoysticks();
		}

		public void Update()
		{
			this.CheckForJoystickChanges();
		}

		public IList<UnityInputJoystickSource.Joystick> GetJoysticks()
		{
			return this._joysticks_readOnly;
		}

		private void CheckForJoystickChanges()
		{
			double unscaledTime = ReInput.time.unscaledTime;
			if (unscaledTime >= this._nextJoystickCheckTime)
			{
				this._nextJoystickCheckTime = unscaledTime + 1.0;
				if (this.DidJoysticksChange())
				{
					this.RefreshJoysticks();
				}
			}
		}

		private bool DidJoysticksChange()
		{
			string[] joystickNames = Input.GetJoystickNames();
			string[] unityJoysticks = this._unityJoysticks;
			this._unityJoysticks = joystickNames;
			if (unityJoysticks.Length != joystickNames.Length)
			{
				return true;
			}
			for (int i = 0; i < joystickNames.Length; i++)
			{
				if (!string.Equals(unityJoysticks[i], joystickNames[i], StringComparison.Ordinal))
				{
					return true;
				}
			}
			return false;
		}

		private void RefreshJoysticks()
		{
			bool[] array = new bool[this._unityJoysticks.Length];
			for (int i = this._joysticks.Count - 1; i >= 0; i--)
			{
				int unityIndex = this._joysticks[i].unityIndex;
				if (unityIndex >= this._unityJoysticks.Length || !string.Equals(this._joysticks[i].deviceName, this._unityJoysticks[unityIndex]))
				{
					bool flag = false;
					for (int j = this._unityJoysticks.Length - 1; j >= 0; j--)
					{
						if (!array[j] && string.Equals(this._unityJoysticks[j], this._joysticks[i].deviceName))
						{
							this._joysticks[i].unityIndex = j;
							array[j] = true;
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						Debug.Log(this._joysticks[i].deviceName + " was disconnected.");
						this._joysticks.RemoveAt(i);
					}
				}
				else
				{
					array[unityIndex] = true;
				}
			}
			for (int k = 0; k < this._unityJoysticks.Length; k++)
			{
				if (!array[k] && !string.IsNullOrEmpty(this._unityJoysticks[k]))
				{
					UnityInputJoystickSource.Joystick joystick;
					if (this._unityJoysticks[k].ToLower().Contains("xbox one") || this._unityJoysticks[k].ToLower().Contains("xbox bluetooth"))
					{
						joystick = new UnityInputJoystickSource.Joystick((long)UnityInputJoystickSource.systemIdCounter++, this._unityJoysticks[k], 7, 16);
						joystick.identifier = new MyPlatformControllerIdentifier
						{
							vendorId = 1118,
							productId = 721
						};
						joystick.vibrationMotorCount = 2;
					}
					else
					{
						joystick = new UnityInputJoystickSource.Joystick((long)UnityInputJoystickSource.systemIdCounter++, this._unityJoysticks[k], 10, 20);
					}
					joystick.unityIndex = k;
					Debug.Log(this._unityJoysticks[k] + " was connected.");
					this._joysticks.Add(joystick);
				}
			}
		}

		public class Joystick : IControllerVibrator
		{
			private const int maxJoysticks = 8;

			private const int maxAxes = 10;

			private const int maxButtons = 20;

			public readonly long systemId;

			public readonly string deviceName;

			public Guid deviceInstanceGuid;

			public readonly int axisCount;

			public readonly int buttonCount;

			public MyPlatformControllerIdentifier identifier;

			public readonly bool[] buttonValues;

			public readonly float[] axisValues;

			public int unityIndex;

			public Joystick(long systemId, string deviceName, int axisCount, int buttonCount)
			{
				this.systemId = systemId;
				this.deviceName = deviceName;
				this.axisCount = axisCount;
				this.buttonCount = buttonCount;
				this.axisValues = new float[axisCount];
				this.buttonValues = new bool[buttonCount];
			}

			public bool GetButtonValue(int index)
			{
				return index < 20 && this.systemId < 8L && Input.GetKey(KeyCode.Joystick1Button0 + this.unityIndex * 20 + index);
			}

			public float GetAxisValue(int index)
			{
				if (index >= 10)
				{
					return 0f;
				}
				if (this.systemId >= 8L)
				{
					return 0f;
				}
				return Input.GetAxis("Joy" + (this.unityIndex + 1).ToString() + "Axis" + (index + 1).ToString());
			}

			public int vibrationMotorCount { get; set; }

			public void SetVibration(int motorIndex, float motorLevel)
			{
				Debug.Log(string.Concat(new string[]
				{
					"Vibrate ",
					this.deviceName,
					": motorIndex: ",
					motorIndex.ToString(),
					", motorLevel: ",
					motorLevel.ToString()
				}));
			}

			public void SetVibration(int motorIndex, float motorLevel, float duration)
			{
				Debug.Log(string.Concat(new string[]
				{
					"Vibrate ",
					this.deviceName,
					": motorIndex: ",
					motorIndex.ToString(),
					", motorLevel: ",
					motorLevel.ToString(),
					", duration: ",
					duration.ToString()
				}));
			}

			public void SetVibration(int motorIndex, float motorLevel, bool stopOtherMotors)
			{
				Debug.Log(string.Concat(new string[]
				{
					"Vibrate ",
					this.deviceName,
					": motorIndex: ",
					motorIndex.ToString(),
					", motorLevel: ",
					motorLevel.ToString(),
					", stopOtherMotors: ",
					stopOtherMotors.ToString()
				}));
			}

			public void SetVibration(int motorIndex, float motorLevel, float duration, bool stopOtherMotors)
			{
				Debug.Log(string.Concat(new string[]
				{
					"Vibrate ",
					this.deviceName,
					": motorIndex: ",
					motorIndex.ToString(),
					", motorLevel: ",
					motorLevel.ToString(),
					", duration: ",
					duration.ToString(),
					", stopOtherMotors: ",
					stopOtherMotors.ToString()
				}));
			}

			public float GetVibration(int motorIndex)
			{
				return 0f;
			}

			public void StopVibration()
			{
				Debug.Log("Stop vibration " + this.deviceName);
			}
		}
	}
}
