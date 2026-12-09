using System;
using System.Collections.Generic;
using UnityEngine;

namespace Light2D
{
	[ExecuteInEditMode]
	public class CustomSprite : MonoBehaviour
	{
		public Color Color = Color.white;

		public Sprite Sprite;

		public int SortingOrder;

		public Material Material;

		protected Color[] _colors;

		protected Vector2[] _uv0;

		protected Vector2[] _uv1;

		protected Vector3[] _vertices;

		protected int[] _triangles;

		protected bool _isMeshDirty;

		protected MeshRenderer _meshRenderer;

		protected MeshFilter _meshFilter;

		protected Mesh _mesh;

		protected Color _oldColor;

		protected Sprite _oldSprite;

		protected Material _oldMaterial;

		protected CustomSprite.MaterialKey _oldMaterialKey;

		public static Dictionary<CustomSprite.MaterialKey, CustomSprite.MaterialValue> MaterialMap = new Dictionary<CustomSprite.MaterialKey, CustomSprite.MaterialValue>();

		private const string GeneratedMaterialName = "Generated Material (DONT change it)";

		private const string GeneratedMeshName = "Generated Mesh (DONT change it)";

		protected Transform tr;

		public bool didEnable;

		public bool IsPartOfStaticBatch
		{
			get
			{
				return this._meshRenderer.isPartOfStaticBatch;
			}
		}

		protected virtual void OnEnable()
		{
			if (!this.didEnable)
			{
				if (Application.isPlaying)
				{
					this.didEnable = true;
				}
				this._colors = new Color[4];
				this._uv1 = new Vector2[4];
				this._uv0 = new Vector2[4];
				this._vertices = new Vector3[4];
				this._triangles = new int[] { 2, 1, 0, 1, 2, 3 };
				this._meshRenderer = base.GetComponent<MeshRenderer>();
				this._meshFilter = base.GetComponent<MeshFilter>();
				if (this._meshRenderer == null)
				{
					this._meshRenderer = base.gameObject.AddComponent<MeshRenderer>();
					Renderer meshRenderer = this._meshRenderer;
					bool flag = false;
					this._meshRenderer.receiveShadows = flag;
					meshRenderer.castShadows = flag;
				}
				if (this._meshFilter == null)
				{
					this._meshFilter = base.gameObject.AddComponent<MeshFilter>();
				}
				this.TryReleaseMesh();
				this._meshFilter.sharedMesh = (this._mesh = new Mesh());
				this._mesh.MarkDynamic();
				this._mesh.name = "Generated Mesh (DONT change it)";
				this.tr = base.transform;
			}
			this.UpdateMeshData(true);
		}

		protected virtual void Start()
		{
			this.UpdateMeshData(true);
		}

		private void OnWillRenderObject()
		{
			this.UpdateMeshData(false);
		}

		public Material GetOrCreateMaterial()
		{
			this.TryReleaseMaterial();
			if (this.Material == null || this.Sprite == null)
			{
				return null;
			}
			CustomSprite.MaterialKey materialKey = new CustomSprite.MaterialKey(this.Material, this.Sprite.texture);
			CustomSprite.MaterialValue materialValue;
			if (!CustomSprite.MaterialMap.TryGetValue(materialKey, out materialValue))
			{
				Material material = global::UnityEngine.Object.Instantiate<Material>(this.Material);
				material.name = "Generated Material (DONT change it)";
				material.mainTexture = this.Sprite.texture;
				materialValue = (CustomSprite.MaterialMap[materialKey] = new CustomSprite.MaterialValue(material, 1));
			}
			else
			{
				materialValue.UsageCount++;
			}
			this._oldMaterialKey = materialKey;
			return materialValue.Material;
		}

		public static Material GetOrCreateMaterial(Material baseMaterial, Texture2D texture, out CustomSprite.MaterialKey materialKey)
		{
			if (baseMaterial == null || texture == null)
			{
				materialKey = null;
				return null;
			}
			CustomSprite.MaterialKey materialKey2;
			materialKey = (materialKey2 = new CustomSprite.MaterialKey(baseMaterial, texture));
			CustomSprite.MaterialKey materialKey3 = materialKey2;
			CustomSprite.MaterialValue materialValue;
			if (!CustomSprite.MaterialMap.TryGetValue(materialKey3, out materialValue))
			{
				Material material = global::UnityEngine.Object.Instantiate<Material>(baseMaterial);
				material.name = "Generated Material (DONT change it)";
				material.mainTexture = texture;
				materialValue = (CustomSprite.MaterialMap[materialKey3] = new CustomSprite.MaterialValue(material, 1));
			}
			else
			{
				materialValue.UsageCount++;
			}
			return materialValue.Material;
		}

		public static void ReleaseMaterial(CustomSprite.MaterialKey key)
		{
			CustomSprite.MaterialValue materialValue;
			if (!CustomSprite.MaterialMap.TryGetValue(key, out materialValue))
			{
				return;
			}
			materialValue.UsageCount--;
			if (materialValue.UsageCount <= 0)
			{
				Util.Destroy(materialValue.Material);
				CustomSprite.MaterialMap.Remove(key);
			}
		}

		private void TryReleaseMesh()
		{
			if (this._meshFilter != null && this._meshFilter.sharedMesh != null && this._meshFilter.sharedMesh.name == "Generated Mesh (DONT change it)" && this._mesh == this._meshFilter.sharedMesh)
			{
				Util.Destroy(this._meshFilter.sharedMesh);
				this._meshFilter.sharedMesh = null;
			}
		}

		private void TryReleaseMaterial()
		{
			if (this._oldMaterialKey != null)
			{
				CustomSprite.ReleaseMaterial(this._oldMaterialKey);
				this._oldMaterialKey = null;
			}
		}

		private void OnDestroy()
		{
			this.TryReleaseMesh();
			this.TryReleaseMaterial();
		}

		protected virtual void UpdateColor()
		{
			for (int i = 0; i < this._colors.Length; i++)
			{
				this._colors[i] = this.Color;
			}
		}

		protected virtual void UpdateSprite()
		{
			if (this.Sprite == null)
			{
				return;
			}
			Rect textureRect = this.Sprite.textureRect;
			Bounds bounds = this.Sprite.bounds;
			Texture2D texture = this.Sprite.texture;
			Point2 point = new Point2(texture.width, texture.height);
			Point2 point2 = ((texture.mipmapCount > 1) ? new Point2(Mathf.NextPowerOfTwo(point.x), Mathf.NextPowerOfTwo(point.y)) : point);
			Vector2 vector = textureRect.size / this.Sprite.pixelsPerUnit / 2f;
			Vector2 vector2 = bounds.center;
			this._vertices[0] = new Vector3(-vector.x + vector2.x, -vector.y + vector2.y, 0f);
			this._vertices[1] = new Vector3(vector.x + vector2.x, -vector.y + vector2.y, 0f);
			this._vertices[2] = new Vector3(-vector.x + vector2.x, vector.y + vector2.y, 0f);
			this._vertices[3] = new Vector3(vector.x + vector2.x, vector.y + vector2.y, 0f);
			this._uv0[0] = new Vector2(textureRect.xMin / (float)point2.x, textureRect.yMin / (float)point2.y);
			this._uv0[1] = new Vector2(textureRect.xMax / (float)point2.x, textureRect.yMin / (float)point2.y);
			this._uv0[2] = new Vector2(textureRect.xMin / (float)point2.x, textureRect.yMax / (float)point2.y);
			this._uv0[3] = new Vector2(textureRect.xMax / (float)point2.x, textureRect.yMax / (float)point2.y);
			for (int i = 0; i < 4; i++)
			{
				this._colors[i] = this.Color;
			}
			this._meshRenderer.sharedMaterial = this.GetOrCreateMaterial();
		}

		protected virtual void UpdateMesh()
		{
			this._mesh.Clear();
			this._mesh.vertices = this._vertices;
			this._mesh.triangles = this._triangles;
			this._mesh.uv = this._uv0;
			this._mesh.uv2 = this._uv1;
			this._mesh.colors = this._colors;
		}

		protected virtual void UpdateMeshData(bool forceUpdate = false)
		{
			this._meshRenderer.sortingOrder = this.SortingOrder;
			if (this.Color != this._oldColor || forceUpdate)
			{
				this.UpdateColor();
				this._isMeshDirty = true;
				this._oldColor = this.Color;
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

		public class MaterialValue
		{
			public Material Material;

			public int UsageCount;

			public MaterialValue(Material material, int usageCount)
			{
				this.Material = material;
				this.UsageCount = usageCount;
			}
		}

		public class MaterialKey : IEquatable<CustomSprite.MaterialKey>
		{
			public Texture2D Texture;

			public Material Material;

			private static readonly IEqualityComparer<CustomSprite.MaterialKey> TextureMaterialComparerInstance = new CustomSprite.MaterialKey.TextureMaterialEqualityComparer();

			public MaterialKey(Material material, Texture2D texture)
			{
				this.Material = material;
				this.Texture = texture;
			}

			public static IEqualityComparer<CustomSprite.MaterialKey> TextureMaterialComparer
			{
				get
				{
					return CustomSprite.MaterialKey.TextureMaterialComparerInstance;
				}
			}

			public bool Equals(CustomSprite.MaterialKey other)
			{
				return !object.ReferenceEquals(null, other) && (object.ReferenceEquals(this, other) || (object.Equals(this.Texture, other.Texture) && object.Equals(this.Material, other.Material)));
			}

			public override bool Equals(object obj)
			{
				return !object.ReferenceEquals(null, obj) && (object.ReferenceEquals(this, obj) || (obj.GetType() == base.GetType() && this.Equals((CustomSprite.MaterialKey)obj)));
			}

			public override int GetHashCode()
			{
				return (((!(this.Texture != null)) ? 0 : this.Texture.GetHashCode()) * 397) ^ ((!(this.Material != null)) ? 0 : this.Material.GetHashCode());
			}

			public static bool operator ==(CustomSprite.MaterialKey left, CustomSprite.MaterialKey right)
			{
				return object.Equals(left, right);
			}

			public static bool operator !=(CustomSprite.MaterialKey left, CustomSprite.MaterialKey right)
			{
				return !object.Equals(left, right);
			}

			private sealed class TextureMaterialEqualityComparer : IEqualityComparer<CustomSprite.MaterialKey>
			{
				public bool Equals(CustomSprite.MaterialKey x, CustomSprite.MaterialKey y)
				{
					return object.ReferenceEquals(x, y) || (!object.ReferenceEquals(x, null) && !object.ReferenceEquals(y, null) && x.GetType() == y.GetType() && object.Equals(x.Texture, y.Texture) && object.Equals(x.Material, y.Material));
				}

				public int GetHashCode(CustomSprite.MaterialKey obj)
				{
					return (((!(obj.Texture != null)) ? 0 : obj.Texture.GetHashCode()) * 397) ^ ((!(obj.Material != null)) ? 0 : obj.Material.GetHashCode());
				}
			}
		}
	}
}
