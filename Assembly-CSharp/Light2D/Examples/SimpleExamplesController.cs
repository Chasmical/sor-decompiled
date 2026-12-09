using System;
using UnityEngine;

namespace Light2D.Examples
{
	public class SimpleExamplesController : MonoBehaviour
	{
		public LightSprite[] ColoredLights = new LightSprite[0];

		public GameObject[] Examples = new GameObject[0];

		public Color[] LightColors = new Color[] { Color.white };

		private int _currExampleIndex;

		private int _currColorIndex;

		private void Start()
		{
			this.UpdateExample();
			this.UpdateColors();
		}

		private void Update()
		{
			if (Input.GetMouseButtonUp(0))
			{
				this._currExampleIndex++;
				if (this._currExampleIndex >= this.Examples.Length)
				{
					this._currExampleIndex = 0;
				}
				this.UpdateExample();
			}
			if (Input.GetMouseButtonUp(1))
			{
				this._currColorIndex++;
				if (this._currColorIndex >= this.LightColors.Length)
				{
					this._currColorIndex = 0;
				}
				this.UpdateColors();
			}
		}

		private void UpdateColors()
		{
			Color color = ((this.LightColors.Length == 0) ? Color.white : this.LightColors[this._currColorIndex]);
			for (int i = 0; i < this.ColoredLights.Length; i++)
			{
				this.ColoredLights[i].Color = color.WithAlpha(this.ColoredLights[i].Color.a);
			}
		}

		private void UpdateExample()
		{
			for (int i = 0; i < this.Examples.Length; i++)
			{
				this.Examples[i].SetActive(i == this._currExampleIndex);
			}
			LightingSystem.Instance.LoopAmbientLight(20);
		}
	}
}
