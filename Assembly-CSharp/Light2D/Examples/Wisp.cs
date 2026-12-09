using System;
using UnityEngine;

namespace Light2D.Examples
{
	public class Wisp : MonoBehaviour
	{
		public float Force;

		public GameObject LineLight;

		private void Update()
		{
			Vector2 vector = Vector2.zero;
			if (Input.GetKey(KeyCode.UpArrow))
			{
				vector += new Vector2(0f, 1f);
			}
			if (Input.GetKey(KeyCode.DownArrow))
			{
				vector += new Vector2(0f, -1f);
			}
			if (Input.GetKey(KeyCode.RightArrow))
			{
				vector += new Vector2(1f, 0f);
			}
			if (Input.GetKey(KeyCode.LeftArrow))
			{
				vector += new Vector2(-1f, 0f);
			}
			if (vector.sqrMagnitude > 0.0001f)
			{
				Vector2 vector2 = vector.normalized * this.Force;
				base.GetComponent<Rigidbody2D>().AddForce(vector2, ForceMode2D.Force);
			}
			float num = (Util.GetMousePosInUnits() - base.transform.position).AngleZ();
			this.LineLight.transform.rotation = Quaternion.Euler(0f, 0f, num);
		}
	}
}
