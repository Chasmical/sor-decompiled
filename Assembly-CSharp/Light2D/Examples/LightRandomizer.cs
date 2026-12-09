using System;
using UnityEngine;

namespace Light2D.Examples
{
	[RequireComponent(typeof(LightSprite))]
	public class LightRandomizer : MonoBehaviour
	{
		public float MinRadius = 5f;

		public float MaxRadius = 35f;

		public float MinLightAlpha = 0.3f;

		public float MaxLightAlpha = 0.8f;

		private void Start()
		{
			LightSprite component = base.GetComponent<LightSprite>();
			component.transform.localScale = Vector3.one * global::UnityEngine.Random.Range(this.MinRadius, this.MaxRadius);
			Vector4 vector = new Vector4(global::UnityEngine.Random.value, global::UnityEngine.Random.value, global::UnityEngine.Random.value, global::UnityEngine.Random.Range(this.MinLightAlpha, this.MaxLightAlpha));
			float num = Mathf.Max(new float[] { vector.x, vector.y, vector.z });
			component.Color = new Color(vector.x / num, vector.y / num, vector.z / num, vector.w);
		}
	}
}
