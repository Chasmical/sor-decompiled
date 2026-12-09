using System;
using UnityEngine;

namespace Light2D.Examples
{
	public class Flare : MonoBehaviour
	{
		public float Lifetime;

		public LightSprite Light;

		public float AlphaGrowTime = 0.5f;

		private float _lifetimeElapsed;

		private Color _startColor;

		private void Start()
		{
			this._startColor = this.Light.Color;
			this.Light.Color = this._startColor.WithAlpha(0f);
		}

		private void Update()
		{
			this._lifetimeElapsed += Time.deltaTime;
			if (this._lifetimeElapsed > this.Lifetime)
			{
				this._lifetimeElapsed = this.Lifetime;
				global::UnityEngine.Object.Destroy(base.gameObject);
			}
			float num = Mathf.Lerp(0f, this._startColor.a, Mathf.Min(this._lifetimeElapsed, this.AlphaGrowTime) / this.AlphaGrowTime);
			this.Light.Color = Color.Lerp(this._startColor.WithAlpha(num), this._startColor.WithAlpha(0f), this._lifetimeElapsed / this.Lifetime);
		}
	}
}
