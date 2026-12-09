using System;
using UnityEngine;

namespace Light2D.Examples
{
	public class SpiderLeg : MonoBehaviour
	{
		public Rigidbody2D Body;

		public Transform ConnectedTransform;

		public Vector2 ConnectedAnchor;

		public float MaxForce = 5000f;

		public float MaxMoveSpeed = 10f;

		public float TargetLength = 10f;

		public float Spring = 100f;

		public float Damper = 10f;

		private Transform _transform;

		private void Awake()
		{
			this._transform = base.transform;
		}

		private void LateUpdate()
		{
			if (this.ConnectedTransform == null || this.Body == null)
			{
				return;
			}
			Vector2 vector = this.ConnectedTransform.TransformPoint(this.ConnectedAnchor);
			Vector2 position = this.Body.position;
			float magnitude = (vector - position).magnitude;
			this._transform.position = position;
			this._transform.localScale = base.transform.localScale.WithY(magnitude);
			this._transform.rotation = Quaternion.Euler(0f, 0f, (position - vector).AngleZ());
		}

		private void FixedUpdate()
		{
			if (this.ConnectedTransform == null || this.Body == null)
			{
				return;
			}
			Vector2 vector = this.ConnectedTransform.TransformPoint(this.ConnectedAnchor);
			Vector2 position = this.Body.position;
			float magnitude = (vector - position).magnitude;
			float num = (this.TargetLength - magnitude) * this.Spring;
			num -= this.Body.velocity.magnitude * this.Damper * Mathf.Sign(num);
			num = Mathf.Clamp(num, -this.MaxForce, this.MaxForce);
			Vector2 vector2 = (this.Body.position - vector) / magnitude * num;
			this.Body.AddForce(vector2, ForceMode2D.Force);
		}

		private void OnDrawGizmos()
		{
			if (this.ConnectedTransform == null || this.Body == null)
			{
				return;
			}
			Vector2 vector = this.ConnectedTransform.TransformPoint(this.ConnectedAnchor);
			Vector2 position = this.Body.position;
			Gizmos.DrawLine(vector, position);
		}
	}
}
