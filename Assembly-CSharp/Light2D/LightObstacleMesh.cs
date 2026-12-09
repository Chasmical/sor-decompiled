using System;
using UnityEngine;

namespace Light2D
{
	public class LightObstacleMesh : MonoBehaviour
	{
		public Color32 MultiplicativeColor;

		public Color AdditiveColor;

		public Material Material;

		private MeshRenderer _parentMeshRenderer;

		private MeshFilter _parentMeshFilter;

		private MeshRenderer _meshRenderer;

		private MeshFilter _meshFilter;

		private Mesh _oldParentMesh;

		private Color32 _oldMulColor;

		private Color _oldAddColor;

		private Material _oldMaterial;

		private CustomSprite.MaterialKey _materialKey;

		private void Awake()
		{
			this._parentMeshRenderer = base.transform.parent.GetComponent<MeshRenderer>();
			this._parentMeshFilter = base.transform.parent.GetComponent<MeshFilter>();
			this._meshRenderer = base.GetComponent<MeshRenderer>();
			if (this._meshRenderer == null)
			{
				this._meshRenderer = base.gameObject.AddComponent<MeshRenderer>();
			}
			this._meshFilter = base.GetComponent<MeshFilter>();
			if (this._meshFilter == null)
			{
				this._meshFilter = base.gameObject.AddComponent<MeshFilter>();
			}
		}

		private void Update()
		{
			this.Refresh();
		}

		private void Refresh()
		{
			if (this._parentMeshFilter == null || this._parentMeshFilter == null || this._meshRenderer == null || this._meshFilter == null || this._parentMeshFilter.sharedMesh == null || this._parentMeshRenderer.sharedMaterial == null)
			{
				if (this._meshRenderer != null)
				{
					this._meshRenderer.enabled = false;
				}
				return;
			}
			bool flag = false;
			if (this._parentMeshFilter.mesh != this._oldParentMesh)
			{
				if (this._meshFilter.mesh != null)
				{
					global::UnityEngine.Object.Destroy(this._meshFilter.mesh);
				}
				this._meshFilter.mesh = global::UnityEngine.Object.Instantiate<Mesh>(this._parentMeshFilter.sharedMesh);
				this._meshFilter.mesh.MarkDynamic();
				this._oldParentMesh = this._parentMeshFilter.sharedMesh;
				flag = true;
			}
			if (this._oldMaterial != this._parentMeshRenderer.sharedMaterial || (this._oldMaterial != null && this._parentMeshRenderer.sharedMaterial != null && this._oldMaterial.mainTexture != this._parentMeshRenderer.sharedMaterial.mainTexture))
			{
				if (this._meshRenderer.sharedMaterial != null && this._materialKey != null)
				{
					CustomSprite.ReleaseMaterial(this._materialKey);
				}
				Material material = ((!(this.Material == null)) ? this.Material : this._parentMeshRenderer.sharedMaterial);
				Texture2D texture2D = this._parentMeshRenderer.sharedMaterial.mainTexture as Texture2D;
				this._meshRenderer.sharedMaterial = CustomSprite.GetOrCreateMaterial(material, texture2D, out this._materialKey);
				this._oldMaterial = this._parentMeshRenderer.sharedMaterial;
			}
			if (!this.MultiplicativeColor.Equals(this._oldMulColor) || this.AdditiveColor != this._oldAddColor || flag)
			{
				Color32[] array = this._meshFilter.mesh.colors32;
				if (array == null || array.Length != this._meshFilter.mesh.vertexCount)
				{
					array = new Color32[this._meshFilter.mesh.vertexCount];
				}
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = this.MultiplicativeColor;
				}
				this._meshFilter.mesh.colors32 = array;
				Vector2 vector = new Vector2(Util.DecodeFloatRGBA(this.AdditiveColor), Util.DecodeFloatRGBA(new Vector4(this.AdditiveColor.a, 0f, 0f)));
				Vector2[] array2 = this._meshFilter.mesh.uv2;
				if (array2 == null || array2.Length != array.Length)
				{
					array2 = new Vector2[array.Length];
				}
				for (int j = 0; j < array2.Length; j++)
				{
					array2[j] = vector;
				}
				this._meshFilter.mesh.uv2 = array2;
				this._oldMulColor = this.MultiplicativeColor;
				this._oldAddColor = this.AdditiveColor;
			}
		}
	}
}
