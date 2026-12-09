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
			}
			else if (this.Shape == LightSprite.LightShape.Line)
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
			if (base.IsPartOfStaticBatch)
			{
				return;
			}
			Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
			if (!localToWorldMatrix.FastEquals(this._modelMatrix) || this._oldLightOrigin != this.LightOrigin || this._oldLightShape != this.Shape || forceUpdate)
			{
				this._modelMatrix = localToWorldMatrix;
				this._oldLightOrigin = this.LightOrigin;
				this._oldLightShape = this.Shape;
				this.UpdatePosition();
				this._isMeshDirty = true;
			}
			base.UpdateMeshData(forceUpdate);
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
			}
			else if (this.Shape == LightSprite.LightShape.Line && this.Sprite != null)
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
