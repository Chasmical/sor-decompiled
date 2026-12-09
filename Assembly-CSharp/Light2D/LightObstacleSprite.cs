using System;
using UnityEngine;

namespace Light2D
{
	[ExecuteInEditMode]
	public class LightObstacleSprite : CustomSprite
	{
		public Renderer GameSpriteRenderer;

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
			}
			base.gameObject.layer = LightingSystem.Instance.LightObstaclesLayer;
			this.UpdateMeshData(true);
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
			if (this._meshRenderer == null || this._meshFilter == null || base.IsPartOfStaticBatch)
			{
				return;
			}
			if (this.GameSpriteRenderer != null && (this.GameSpriteRenderer != this._oldGameSpriteRenderer || forceUpdate || (this._oldUnitySprite != null && this._oldUnitySprite.sprite != null && this._oldUnitySprite.sprite != this.Sprite) || (this._oldCustomSprite != null && this._oldCustomSprite.Sprite != null && this._oldCustomSprite.Sprite != this.Sprite)))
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
			if (this._oldSecondaryColor != this.AdditiveColor || forceUpdate)
			{
				this.UpdateSecondaryColor();
				this._oldSecondaryColor = this.AdditiveColor;
				this._isMeshDirty = true;
			}
			base.UpdateMeshData(forceUpdate);
		}
	}
}
