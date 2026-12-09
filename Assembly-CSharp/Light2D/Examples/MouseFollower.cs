using System;
using UnityEngine;

namespace Light2D.Examples
{
	public class MouseFollower : MonoBehaviour
	{
		public bool RightClickRotation;

		private Vector2 _pressPos;

		private void LateUpdate()
		{
			if (Input.GetMouseButtonDown(0))
			{
				this._pressPos = Util.GetMousePosInUnits();
			}
			if (Input.GetMouseButton(0) && this.RightClickRotation)
			{
				Vector2 vector = Util.GetMousePosInUnits() - this._pressPos;
				if (vector.sqrMagnitude > 0.010000001f)
				{
					float num = vector.AngleZ();
					base.transform.rotation = Quaternion.Euler(0f, 0f, num);
					return;
				}
			}
			else
			{
				Vector3 vector2 = Util.GetMousePosInUnits();
				vector2.z = base.transform.position.z;
				base.transform.position = vector2;
			}
		}
	}
}
