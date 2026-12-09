using System;
using UnityEngine;

namespace Light2D.Examples
{
	public class Bat : MonoBehaviour
	{
		public Rect FlyRect;

		public float MoveSpeed;

		public float RotationLerpFactor;

		private Vector2 _flyTarget;

		private const float _targetSqDist = 1f;

		private void OnEnable()
		{
			this.FindNewFlyTarget();
		}

		private void Update()
		{
			Vector3 position = base.transform.position;
			Quaternion rotation = base.transform.rotation;
			while ((position - this._flyTarget).sqrMagnitude < 1f)
			{
				this.FindNewFlyTarget();
			}
			Vector3 vector = rotation * new Vector3(0f, 1f, 0f);
			Quaternion quaternion = Quaternion.Euler(0f, 0f, (this._flyTarget - position).AngleZ());
			base.transform.rotation = Quaternion.Lerp(rotation, quaternion, this.RotationLerpFactor * Time.deltaTime);
			base.transform.position = position + vector * this.MoveSpeed * Time.deltaTime;
		}

		private void FindNewFlyTarget()
		{
			float num = global::UnityEngine.Random.Range(this.FlyRect.xMin, this.FlyRect.xMax);
			float num2 = global::UnityEngine.Random.Range(this.FlyRect.yMin, this.FlyRect.yMax);
			this._flyTarget = new Vector2(num, num2);
		}

		private void OnDrawGizmosSelected()
		{
			Gizmos.DrawWireCube(this.FlyRect.center, this.FlyRect.size);
		}
	}
}
