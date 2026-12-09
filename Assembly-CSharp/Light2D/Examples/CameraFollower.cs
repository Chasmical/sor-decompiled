using System;
using UnityEngine;

namespace Light2D.Examples
{
	public class CameraFollower : MonoBehaviour
	{
		public Rigidbody2D Followed;

		public float CameraPositionLerp = 0.02f;

		public float VelocityMul = 1f;

		public float VelocitySmoothnessLerp = 0.9f;

		public float MinAccountedSpeed = 10f;

		public float CamBordersMul = 0.8f;

		public float InstantJumpDistance = 50f;

		private Transform _cameraTransform;

		private Vector2 _smoothVelocity;

		private Camera _camera;

		private void OnEnable()
		{
			this._camera = Camera.main;
			this._cameraTransform = this._camera.transform;
			this._cameraTransform.position = this._cameraTransform.position.WithXY(this.Followed.position);
		}

		private void Start()
		{
			this._cameraTransform.position = this._cameraTransform.position.WithXY(this.Followed.position);
		}

		private void Update()
		{
			if (this.Followed != null)
			{
				Vector3 position = this._cameraTransform.position;
				Vector2 position2 = this.Followed.position;
				Vector2 vector = ((this.Followed.velocity.sqrMagnitude <= this.MinAccountedSpeed * this.MinAccountedSpeed) ? Vector2.zero : this.Followed.velocity);
				this._smoothVelocity = Vector2.Lerp(vector, this._smoothVelocity, this.VelocitySmoothnessLerp);
				Vector2 vector2 = position2 + this._smoothVelocity * this.VelocityMul;
				float num = this._camera.orthographicSize * this._camera.aspect * this.CamBordersMul;
				float num2 = this._camera.orthographicSize * this.CamBordersMul;
				Vector2 vector3 = position2 - vector2;
				if (vector3.x > num)
				{
					vector2.x = position2.x - num;
				}
				if (vector3.x < -num)
				{
					vector2.x = position2.x + num;
				}
				if (vector3.y > num2)
				{
					vector2.y = position2.y - num2;
				}
				if (vector3.y < -num2)
				{
					vector2.y = position2.y + num2;
				}
				Vector2 vector4 = (((position2 - position).sqrMagnitude >= this.InstantJumpDistance * this.InstantJumpDistance) ? position2 : Vector2.Lerp(position, vector2, this.CameraPositionLerp * Time.deltaTime));
				this._cameraTransform.position = position.WithXY(vector4);
			}
		}
	}
}
