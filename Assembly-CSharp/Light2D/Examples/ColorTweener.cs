using System;
using UnityEngine;

namespace Light2D.Examples
{
	public class ColorTweener : MonoBehaviour
	{
		public float TweenInterval = 2.5f;

		public float ColorMul = 2f;

		private SpriteRenderer _spriteRenderer;

		private float _timer;

		private Color _targetColor;

		private Color _startColor;

		private void OnEnable()
		{
			this._spriteRenderer = base.GetComponent<SpriteRenderer>();
		}

		private void Update()
		{
			if (this._spriteRenderer == null)
			{
				return;
			}
			this._timer -= Time.deltaTime;
			if (this._timer <= 0f)
			{
				this._timer = this.TweenInterval;
				this._startColor = this._spriteRenderer.color;
				this._targetColor = new Vector4(Mathf.Clamp01(global::UnityEngine.Random.value * this.ColorMul), Mathf.Clamp01(global::UnityEngine.Random.value * this.ColorMul), Mathf.Clamp01(global::UnityEngine.Random.value * this.ColorMul), Mathf.Clamp01(global::UnityEngine.Random.value * this.ColorMul));
			}
			this._spriteRenderer.color = Color.Lerp(this._startColor, this._targetColor, 1f - this._timer / this.TweenInterval);
		}
	}
}
