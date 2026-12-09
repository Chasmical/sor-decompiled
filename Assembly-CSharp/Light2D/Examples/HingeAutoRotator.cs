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
			float num = Mathf.DeltaAngle(this.WorldAngle ? this.TargetAngle : (this._jointRigidbody.rotation - this.TargetAngle), this.Joint.connectedBody.rotation);
			JointMotor2D motor = this.Joint.motor;
			motor.motorSpeed = Mathf.Clamp(-num * this.Speed, -this.MaxSpeed, this.MaxSpeed);
			this.Joint.motor = motor;
		}
	}
}
