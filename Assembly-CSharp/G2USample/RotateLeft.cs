using System;
using UnityEngine;

namespace G2USample
{
	public class RotateLeft : MonoBehaviour
	{
		private Transform _MyTransform;

		private const float _MyRotationRate = -10f;

		public float Speed = 1f;

		private void Start()
		{
			this._MyTransform = base.GetComponent<Transform>();
		}

		private void Update()
		{
			float num = Time.deltaTime * -10f * this.Speed;
			this._MyTransform.Rotate(0f, num, 0f);
		}
	}
}
