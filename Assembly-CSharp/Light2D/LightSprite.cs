using System;
using UnityEngine;

namespace Light2D
{
	[ExecuteInEditMode]
	public class LightSprite : CustomSprite
	{
		public Vector2 LightOrigin = Vector2.zero;

		public LightSprite.LightShape Shape;

		private Matrix4x4 _modelMatrix;

		private Vector2 _oldLightOrigin;

		private LightSprite.LightShape _oldLightShape;

		public bool mustForceUpdate;

		public bool animatedLight;

		public bool animatedSimple;

		public bool alphaChanged;

		public bool rogueLight;

		public bool bulletChanges;

		protected override void Start()
		{
			base.Start();
			GameController.gameController.lightSprites.Add(base.gameObject);
			GameController.gameController.lightSpritePositions.Add(base.transform.position);
		}

		private void UpdatePosition()
		{
			if (this.Sprite == null || !Application.isPlaying)
			{
				return;
			}
			Matrix4x4 modelMatrix = this._modelMatrix;
			Vector2 vector = this.Sprite.bounds.size;
			if (this.Shape == LightSprite.LightShape.Point)
			{
				Vector3 vector2 = modelMatrix.MultiplyPoint(this.LightOrigin.Mul(vector));
				for (int i = 0; i < this._uv1.Length; i++)
				{
					this._uv1[i] = vector2;
				}
				return;
			}
			if (this.Shape == LightSprite.LightShape.Line)
			{
				Vector3 vector3 = modelMatrix.MultiplyPoint(new Vector2(-0.5f, this.LightOrigin.y).Mul(vector));
				Vector3 vector4 = modelMatrix.MultiplyPoint(new Vector2(0.5f, this.LightOrigin.y).Mul(vector));
				this._uv1[0] = vector3;
				this._uv1[1] = vector4;
				this._uv1[2] = vector3;
				this._uv1[3] = vector4;
			}
		}

		protected override void UpdateMeshData(bool forceUpdate = false)
		{
			if (forceUpdate || this.mustForceUpdate || this.rogueLight || this.bulletChanges)
			{
				Matrix4x4 localToWorldMatrix = this.tr.localToWorldMatrix;
				this._modelMatrix = localToWorldMatrix;
				this._oldLightOrigin = this.LightOrigin;
				this._oldLightShape = this.Shape;
				this.UpdatePosition();
				this._isMeshDirty = true;
			}
			if (this.animatedLight || forceUpdate || this.alphaChanged || this.mustForceUpdate)
			{
				this.UpdateColor();
				if (!this.animatedSimple)
				{
					this._isMeshDirty = true;
				}
				this._oldColor = this.Color;
				this.alphaChanged = false;
				this.mustForceUpdate = false;
			}
			if (this.Sprite != this._oldSprite || forceUpdate)
			{
				this.UpdateSprite();
				this._isMeshDirty = true;
				this._oldSprite = this.Sprite;
				this._oldMaterial = this.Material;
			}
			if (this._isMeshDirty)
			{
				this.UpdateMesh();
				this._isMeshDirty = false;
			}
		}

		private void OnDrawGizmosSelected()
		{
			if (this.Sprite == null)
			{
				return;
			}
			Vector3 size = this.Sprite.bounds.size;
			if (this.Shape == LightSprite.LightShape.Point)
			{
				Vector3 vector = base.transform.TransformPoint(this.LightOrigin);
				Gizmos.DrawLine(vector + base.transform.TransformDirection(new Vector2(-0.1f, 0f)), vector + base.transform.TransformDirection(new Vector2(0.1f, 0f)));
				Gizmos.DrawLine(vector + base.transform.TransformDirection(new Vector2(0f, -0.1f)), vector + base.transform.TransformDirection(new Vector2(0f, 0.1f)));
				return;
			}
			if (this.Shape == LightSprite.LightShape.Line && this.Sprite != null)
			{
				Vector3 vector2 = base.transform.TransformPoint(new Vector3(-0.5f, this.LightOrigin.y).Mul(size));
				Vector3 vector3 = base.transform.TransformPoint(new Vector3(0.5f, this.LightOrigin.y).Mul(size));
				Gizmos.DrawLine(vector2, vector3);
			}
		}

		public enum LightShape
		{
			Point,
			Line
		}
	}
}
