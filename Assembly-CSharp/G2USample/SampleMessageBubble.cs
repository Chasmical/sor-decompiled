using System;
using UnityEngine;

namespace G2USample
{
	public class SampleMessageBubble : MonoBehaviour
	{
		public string MyText = string.Empty;

		private TextMesh _MyTextMesh;

		private Vector3 _FallRate;

		private float _TimeElapsed;

		private const float MaxTime = 0.5f;

		private void Start()
		{
			TextMesh componentInChildren = base.GetComponentInChildren<TextMesh>();
			if (componentInChildren != null)
			{
				this._MyTextMesh = componentInChildren;
			}
			this._FallRate = new Vector3(0f, -3f, 0f);
			if (this._MyTextMesh != null)
			{
				this._MyTextMesh.text = this.MyText;
			}
		}

		private void Update()
		{
			this._TimeElapsed += Time.deltaTime;
			Vector3 fallRate = this._FallRate;
			fallRate.y *= Time.deltaTime;
			base.transform.position += fallRate;
			if (this._TimeElapsed >= 0.5f)
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}
}
