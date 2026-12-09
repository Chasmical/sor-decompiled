using System;
using UnityEngine;

namespace Light2D
{
	[ExecuteInEditMode]
	public class LightObstacleSprite : CustomSprite
	{
		public Renderer GameSpriteRenderer;

		public bool gotGameSpriteRenderer;

		public Color AdditiveColor;

		private Color _oldSecondaryColor;

		private Renderer _oldGameSpriteRenderer;

		private SpriteRenderer _oldUnitySprite;

		private CustomSprite _oldCustomSprite;

		protected override void OnEnable()
		{
			base.OnEnable();
			if (this.GameSpriteRenderer == null && base.transform.parent != null)
			{
				this.GameSpriteRenderer = base.transform.parent.gameObject.GetComponent<Renderer>();
				this.gotGameSpriteRenderer = true;
			}
			base.gameObject.layer = LightingSystem.Instance.LightObstaclesLayer;
			this.UpdateMeshData(true);
			GameController.gameController.lightObstacles.Add(base.gameObject);
			GameController.gameController.lightObstaclePositions.Add(base.transform.position);
		}

		private void UpdateSecondaryColor()
		{
			Vector2 vector = new Vector2(Util.DecodeFloatRGBA(this.AdditiveColor), Util.DecodeFloatRGBA(new Vector4(this.AdditiveColor.a, 0f, 0f)));
			for (int i = 0; i < this._uv1.Length; i++)
			{
				this._uv1[i] = vector;
			}
		}

		protected override void UpdateMeshData(bool forceUpdate = false)
		{
			if (forceUpdate)
			{
				if (this.gotGameSpriteRenderer)
				{
					this._oldGameSpriteRenderer = this.GameSpriteRenderer;
					this._oldCustomSprite = this.GameSpriteRenderer.GetComponent<CustomSprite>();
					if (this._oldCustomSprite != null)
					{
						this.Sprite = this._oldCustomSprite.Sprite;
					}
					else
					{
						this._oldUnitySprite = this.GameSpriteRenderer.GetComponent<SpriteRenderer>();
						if (this._oldUnitySprite != null)
						{
							this.Sprite = this._oldUnitySprite.sprite;
						}
					}
				}
				this.UpdateSecondaryColor();
				this._oldSecondaryColor = this.AdditiveColor;
				this.UpdateSprite();
				this._oldSprite = this.Sprite;
				this._oldMaterial = this.Material;
				this.UpdateMesh();
			}
		}
	}
}
