using System;
using UnityEngine;

namespace Light2D.Examples
{
	public class RotationTweener : MonoBehaviour
	{
		public float AngularSpeed;

		private void Update()
		{
			base.transform.rotation *= Quaternion.Euler(0f, 0f, this.AngularSpeed * Time.deltaTime);
		}
	}
}
