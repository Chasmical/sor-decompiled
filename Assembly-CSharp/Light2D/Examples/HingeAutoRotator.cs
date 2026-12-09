using System;
using UnityEngine;

namespace Light2D.Examples
{
	public class HingeAutoRotator : MonoBehaviour
	{
		public float TargetAngle;

		public bool WorldAngle = true;

		public float Speed = 1f;

		public float MaxSpeed = 360f;

		public HingeJoint2D Joint;

		private Rigidbody2D _jointRigidbody;

		private void Awake()
		{
			if (this.Joint == null)
			{
				this.Joint = base.GetComponent<HingeJoint2D>();
			}
			this._jointRigidbody = this.Joint.GetComponent<Rigidbody2D>();
		}

		private void Update()
		{
			float num = ((!this.WorldAngle) ? (this._jointRigidbody.rotation - this.TargetAngle) : this.TargetAngle);
			float num2 = Mathf.DeltaAngle(num, this.Joint.connectedBody.rotation);
			JointMotor2D motor = this.Joint.motor;
			motor.motorSpeed = Mathf.Clamp(-num2 * this.Speed, -this.MaxSpeed, this.MaxSpeed);
			this.Joint.motor = motor;
		}
	}
}
