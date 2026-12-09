using System;
using UnityEngine;

namespace Rewired.Demos.CustomPlatform
{
	public class VibrationTest : MonoBehaviour
	{
		public int playerId;

		public float vibrationIncrement = 0.1f;

		private float[] motors = new float[2];

		private static readonly string[] action_motors = new string[] { "VibrationMotor0", "VibrationMotor1" };

		private static readonly string action_stop = "StopVibration";

		private Player player
		{
			get
			{
				return ReInput.players.GetPlayer(this.playerId);
			}
		}

		private void Update()
		{
			for (int i = 0; i < VibrationTest.action_motors.Length; i++)
			{
				if (this.player.GetButtonDown(VibrationTest.action_motors[i]))
				{
					this.SetVibration(i, Mathf.Clamp01(this.motors[i] + this.vibrationIncrement));
				}
				if (this.player.GetNegativeButtonDown(VibrationTest.action_motors[i]))
				{
					this.SetVibration(i, Mathf.Clamp01(this.motors[i] - this.vibrationIncrement));
				}
			}
			if (this.player.GetButtonDown(VibrationTest.action_stop))
			{
				this.StopVibration();
			}
		}

		private void StopVibration()
		{
			this.player.StopVibration();
			Array.Clear(this.motors, 0, this.motors.Length);
		}

		private void SetVibration(int motorIndex, float value)
		{
			this.motors[motorIndex] = value;
			this.player.SetVibration(motorIndex, this.motors[motorIndex]);
		}
	}
}
