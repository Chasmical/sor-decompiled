using System;
using System.Collections.Generic;
using tk2dRuntime;
using UnityEngine;

[AddComponentMenu("2D Toolkit/Sprite/tk2dStaticSpriteBatcher")]
[ExecuteInEditMode]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class tk2dStaticSpriteBatcher : MonoBehaviour, ISpriteCollectionForceBuild
{
	public static int CURRENT_VERSION = 3;

	public int version;

	public tk2dBatchedSprite[] batchedSprites;

	public tk2dTextMeshData[] allTextMeshData;

	public tk2dSpriteCollectionData spriteCollection;

	[SerializeField]
	private tk2dStaticSpriteBatcher.Flags flags = tk2dStaticSpriteBatcher.Flags.GenerateCollider;

	private Mesh mesh;

	private Mesh colliderMesh;

	[SerializeField]
	private Vector3 _scale = new Vector3(1f, 1f, 1f);

	public bool CheckFlag(tk2dStaticSpriteBatcher.Flags mask)
	{
		return (this.flags & mask) > tk2dStaticSpriteBatcher.Flags.None;
	}

	public void SetFlag(tk2dStaticSpriteBatcher.Flags mask, bool value)
	{
		if (this.CheckFlag(mask) != value)
		{
			if (value)
			{
				this.flags |= mask;
			}
			else
			{
				this.flags &= ~mask;
			}
			this.Build();
		}
	}

	private void Awake()
	{
		this.Build();
	}

	private bool UpgradeData()
	{
		if (this.version == tk2dStaticSpriteBatcher.CURRENT_VERSION)
		{
			return false;
		}
		if (this._scale == Vector3.zero)
		{
			this._scale = Vector3.one;
		}
		if (this.version < 2 && this.batchedSprites != null)
		{
			tk2dBatchedSprite[] array = this.batchedSprites;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].parentId = -1;
			}
		}
		if (this.version < 3)
		{
			if (this.batchedSprites != null)
			{
				foreach (tk2dBatchedSprite tk2dBatchedSprite in this.batchedSprites)
				{
					if (tk2dBatchedSprite.spriteId == -1)
					{
						tk2dBatchedSprite.type = tk2dBatchedSprite.Type.EmptyGameObject;
					}
					else
					{
						tk2dBatchedSprite.type = tk2dBatchedSprite.Type.Sprite;
						if (tk2dBatchedSprite.spriteCollection == null)
						{
							tk2dBatchedSprite.spriteCollection = this.spriteCollection;
						}
					}
				}
				this.UpdateMatrices();
			}
			this.spriteCollection = null;
		}
		this.version = tk2dStaticSpriteBatcher.CURRENT_VERSION;
		return true;
	}

	protected void OnDestroy()
	{
		if (this.mesh)
		{
			global::UnityEngine.Object.Destroy(this.mesh);
		}
		if (this.colliderMesh)
		{
			global::UnityEngine.Object.Destroy(this.colliderMesh);
		}
	}

	public void UpdateMatrices()
	{
		bool flag = false;
		tk2dBatchedSprite[] array = this.batchedSprites;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].parentId != -1)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Matrix4x4 matrix4x = default(Matrix4x4);
			List<tk2dBatchedSprite> list = new List<tk2dBatchedSprite>(this.batchedSprites);
			list.Sort((tk2dBatchedSprite a, tk2dBatchedSprite b) => a.parentId.CompareTo(b.parentId));
			using (List<tk2dBatchedSprite>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					tk2dBatchedSprite tk2dBatchedSprite = enumerator.Current;
					matrix4x.SetTRS(tk2dBatchedSprite.position, tk2dBatchedSprite.rotation, tk2dBatchedSprite.localScale);
					tk2dBatchedSprite.relativeMatrix = ((tk2dBatchedSprite.parentId == -1) ? Matrix4x4.identity : this.batchedSprites[tk2dBatchedSprite.parentId].relativeMatrix) * matrix4x;
				}
				return;
			}
		}
		foreach (tk2dBatchedSprite tk2dBatchedSprite2 in this.batchedSprites)
		{
			tk2dBatchedSprite2.relativeMatrix.SetTRS(tk2dBatchedSprite2.position, tk2dBatchedSprite2.rotation, tk2dBatchedSprite2.localScale);
		}
	}

	public void Build()
	{
		this.UpgradeData();
		if (this.mesh == null)
		{
			this.mesh = new Mesh();
			this.mesh.hideFlags = HideFlags.DontSave;
			base.GetComponent<MeshFilter>().mesh = this.mesh;
		}
		else
		{
			this.mesh.Clear();
		}
		if (this.colliderMesh)
		{
			global::UnityEngine.Object.Destroy(this.colliderMesh);
			this.colliderMesh = null;
		}
		if (this.batchedSprites != null && this.batchedSprites.Length != 0)
		{
			this.SortBatchedSprites();
			this.BuildRenderMesh();
			this.BuildPhysicsMesh();
		}
	}

	private void SortBatchedSprites()
	{
		List<tk2dBatchedSprite> list = new List<tk2dBatchedSprite>();
		List<tk2dBatchedSprite> list2 = new List<tk2dBatchedSprite>();
		List<tk2dBatchedSprite> list3 = new List<tk2dBatchedSprite>();
		foreach (tk2dBatchedSprite tk2dBatchedSprite in this.batchedSprites)
		{
			if (!tk2dBatchedSprite.IsDrawn)
			{
				list3.Add(tk2dBatchedSprite);
			}
			else
			{
				Material material = this.GetMaterial(tk2dBatchedSprite);
				if (material != null)
				{
					if (material.renderQueue == 2000)
					{
						list.Add(tk2dBatchedSprite);
					}
					else
					{
						list2.Add(tk2dBatchedSprite);
					}
				}
				else
				{
					list.Add(tk2dBatchedSprite);
				}
			}
		}
		List<tk2dBatchedSprite> list4 = new List<tk2dBatchedSprite>(list.Count + list2.Count + list3.Count);
		list4.AddRange(list);
		list4.AddRange(list2);
		list4.AddRange(list3);
		Dictionary<tk2dBatchedSprite, int> dictionary = new Dictionary<tk2dBatchedSprite, int>();
		int num = 0;
		foreach (tk2dBatchedSprite tk2dBatchedSprite2 in list4)
		{
			dictionary[tk2dBatchedSprite2] = num++;
		}
		foreach (tk2dBatchedSprite tk2dBatchedSprite3 in list4)
		{
			if (tk2dBatchedSprite3.parentId != -1)
			{
				tk2dBatchedSprite3.parentId = dictionary[this.batchedSprites[tk2dBatchedSprite3.parentId]];
			}
		}
		this.batchedSprites = list4.ToArray();
	}

	private Material GetMaterial(tk2dBatchedSprite bs)
	{
		tk2dBatchedSprite.Type type = bs.type;
		if (type == tk2dBatchedSprite.Type.EmptyGameObject)
		{
			return null;
		}
		if (type != tk2dBatchedSprite.Type.TextMesh)
		{
			return bs.GetSpriteDefinition().materialInst;
		}
		return this.allTextMeshData[bs.xRefId].font.materialInst;
	}

	private void BuildRenderMesh()
	{
		List<Material> list = new List<Material>();
		List<List<int>> list2 = new List<List<int>>();
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = this.CheckFlag(tk2dStaticSpriteBatcher.Flags.FlattenDepth);
		foreach (tk2dBatchedSprite tk2dBatchedSprite in this.batchedSprites)
		{
			tk2dSpriteDefinition spriteDefinition = tk2dBatchedSprite.GetSpriteDefinition();
			if (spriteDefinition != null)
			{
				flag |= spriteDefinition.normals != null && spriteDefinition.normals.Length != 0;
				flag2 |= spriteDefinition.tangents != null && spriteDefinition.tangents.Length != 0;
			}
			if (tk2dBatchedSprite.type == tk2dBatchedSprite.Type.TextMesh)
			{
				tk2dTextMeshData tk2dTextMeshData = this.allTextMeshData[tk2dBatchedSprite.xRefId];
				if (tk2dTextMeshData.font != null && tk2dTextMeshData.font.inst.textureGradients)
				{
					flag3 = true;
				}
			}
		}
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		int num = 0;
		foreach (tk2dBatchedSprite tk2dBatchedSprite2 in this.batchedSprites)
		{
			if (!tk2dBatchedSprite2.IsDrawn)
			{
				break;
			}
			tk2dSpriteDefinition spriteDefinition2 = tk2dBatchedSprite2.GetSpriteDefinition();
			int num2 = 0;
			int num3 = 0;
			switch (tk2dBatchedSprite2.type)
			{
			case tk2dBatchedSprite.Type.Sprite:
				if (spriteDefinition2 != null)
				{
					tk2dSpriteGeomGen.GetSpriteGeomDesc(out num2, out num3, spriteDefinition2);
				}
				break;
			case tk2dBatchedSprite.Type.TiledSprite:
				if (spriteDefinition2 != null)
				{
					tk2dSpriteGeomGen.GetTiledSpriteGeomDesc(out num2, out num3, spriteDefinition2, tk2dBatchedSprite2.Dimensions);
				}
				break;
			case tk2dBatchedSprite.Type.SlicedSprite:
				if (spriteDefinition2 != null)
				{
					tk2dSpriteGeomGen.GetSlicedSpriteGeomDesc(out num2, out num3, spriteDefinition2, tk2dBatchedSprite2.CheckFlag(tk2dBatchedSprite.Flags.SlicedSprite_BorderOnly));
				}
				break;
			case tk2dBatchedSprite.Type.ClippedSprite:
				if (spriteDefinition2 != null)
				{
					tk2dSpriteGeomGen.GetClippedSpriteGeomDesc(out num2, out num3, spriteDefinition2);
				}
				break;
			case tk2dBatchedSprite.Type.TextMesh:
			{
				tk2dTextMeshData tk2dTextMeshData2 = this.allTextMeshData[tk2dBatchedSprite2.xRefId];
				tk2dTextGeomGen.GetTextMeshGeomDesc(out num2, out num3, tk2dTextGeomGen.Data(tk2dTextMeshData2, tk2dTextMeshData2.font.inst, tk2dBatchedSprite2.FormattedText));
				break;
			}
			}
			num += num2;
			list3.Add(num2);
			list4.Add(num3);
		}
		Vector3[] array2 = (flag ? new Vector3[num] : null);
		Vector4[] array3 = (flag2 ? new Vector4[num] : null);
		Vector3[] array4 = new Vector3[num];
		Color32[] array5 = new Color32[num];
		Vector2[] array6 = new Vector2[num];
		Vector2[] array7 = (flag3 ? new Vector2[num] : null);
		int num4 = 0;
		Material material = null;
		List<int> list5 = null;
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m00 = this._scale.x;
		identity.m11 = this._scale.y;
		identity.m22 = this._scale.z;
		int num5 = 0;
		foreach (tk2dBatchedSprite tk2dBatchedSprite3 in this.batchedSprites)
		{
			if (!tk2dBatchedSprite3.IsDrawn)
			{
				break;
			}
			if (tk2dBatchedSprite3.type == tk2dBatchedSprite.Type.EmptyGameObject)
			{
				num5++;
			}
			else
			{
				tk2dSpriteDefinition spriteDefinition3 = tk2dBatchedSprite3.GetSpriteDefinition();
				int num6 = list3[num5];
				int num7 = list4[num5];
				Material material2 = this.GetMaterial(tk2dBatchedSprite3);
				if (material2 != material)
				{
					if (material != null)
					{
						list.Add(material);
						list2.Add(list5);
					}
					material = material2;
					list5 = new List<int>();
				}
				Vector3[] array8 = new Vector3[num6];
				Vector2[] array9 = new Vector2[num6];
				Vector2[] array10 = (flag3 ? new Vector2[num6] : null);
				Color32[] array11 = new Color32[num6];
				Vector3[] array12 = (flag ? new Vector3[num6] : null);
				Vector4[] array13 = (flag2 ? new Vector4[num6] : null);
				int[] array14 = new int[num7];
				Vector3 zero = Vector3.zero;
				Vector3 zero2 = Vector3.zero;
				switch (tk2dBatchedSprite3.type)
				{
				case tk2dBatchedSprite.Type.Sprite:
					if (spriteDefinition3 != null)
					{
						tk2dSpriteGeomGen.SetSpriteGeom(array8, array9, array12, array13, 0, spriteDefinition3, Vector3.one);
						tk2dSpriteGeomGen.SetSpriteIndices(array14, 0, num4, spriteDefinition3);
					}
					break;
				case tk2dBatchedSprite.Type.TiledSprite:
					if (spriteDefinition3 != null)
					{
						tk2dSpriteGeomGen.SetTiledSpriteGeom(array8, array9, 0, out zero, out zero2, spriteDefinition3, Vector3.one, tk2dBatchedSprite3.Dimensions, tk2dBatchedSprite3.anchor, tk2dBatchedSprite3.BoxColliderOffsetZ, tk2dBatchedSprite3.BoxColliderExtentZ);
						tk2dSpriteGeomGen.SetTiledSpriteIndices(array14, 0, num4, spriteDefinition3, tk2dBatchedSprite3.Dimensions);
					}
					break;
				case tk2dBatchedSprite.Type.SlicedSprite:
					if (spriteDefinition3 != null)
					{
						tk2dSpriteGeomGen.SetSlicedSpriteGeom(array8, array9, 0, out zero, out zero2, spriteDefinition3, Vector3.one, tk2dBatchedSprite3.Dimensions, tk2dBatchedSprite3.SlicedSpriteBorderBottomLeft, tk2dBatchedSprite3.SlicedSpriteBorderTopRight, tk2dBatchedSprite3.anchor, tk2dBatchedSprite3.BoxColliderOffsetZ, tk2dBatchedSprite3.BoxColliderExtentZ);
						tk2dSpriteGeomGen.SetSlicedSpriteIndices(array14, 0, num4, spriteDefinition3, tk2dBatchedSprite3.CheckFlag(tk2dBatchedSprite.Flags.SlicedSprite_BorderOnly));
					}
					break;
				case tk2dBatchedSprite.Type.ClippedSprite:
					if (spriteDefinition3 != null)
					{
						tk2dSpriteGeomGen.SetClippedSpriteGeom(array8, array9, 0, out zero, out zero2, spriteDefinition3, Vector3.one, tk2dBatchedSprite3.ClippedSpriteRegionBottomLeft, tk2dBatchedSprite3.ClippedSpriteRegionTopRight, tk2dBatchedSprite3.BoxColliderOffsetZ, tk2dBatchedSprite3.BoxColliderExtentZ);
						tk2dSpriteGeomGen.SetClippedSpriteIndices(array14, 0, num4, spriteDefinition3);
					}
					break;
				case tk2dBatchedSprite.Type.TextMesh:
				{
					tk2dTextMeshData tk2dTextMeshData3 = this.allTextMeshData[tk2dBatchedSprite3.xRefId];
					tk2dTextGeomGen.GeomData geomData = tk2dTextGeomGen.Data(tk2dTextMeshData3, tk2dTextMeshData3.font.inst, tk2dBatchedSprite3.FormattedText);
					int num8 = tk2dTextGeomGen.SetTextMeshGeom(array8, array9, array10, array11, 0, geomData);
					if (!geomData.fontInst.isPacked)
					{
						Color32 color = tk2dTextMeshData3.color;
						Color32 color2 = (tk2dTextMeshData3.useGradient ? tk2dTextMeshData3.color2 : tk2dTextMeshData3.color);
						for (int j = 0; j < array11.Length; j++)
						{
							Color32 color3 = ((j % 4 < 2) ? color : color2);
							byte b = array11[j].r * color3.r / byte.MaxValue;
							byte b2 = array11[j].g * color3.g / byte.MaxValue;
							byte b3 = array11[j].b * color3.b / byte.MaxValue;
							byte b4 = array11[j].a * color3.a / byte.MaxValue;
							if (geomData.fontInst.premultipliedAlpha)
							{
								b = b * b4 / byte.MaxValue;
								b2 = b2 * b4 / byte.MaxValue;
								b3 = b3 * b4 / byte.MaxValue;
							}
							array11[j] = new Color32(b, b2, b3, b4);
						}
					}
					tk2dTextGeomGen.SetTextMeshIndices(array14, 0, num4, geomData, num8);
					break;
				}
				}
				tk2dBatchedSprite3.CachedBoundsCenter = zero;
				tk2dBatchedSprite3.CachedBoundsExtents = zero2;
				if (num6 > 0 && tk2dBatchedSprite3.type != tk2dBatchedSprite.Type.TextMesh)
				{
					bool flag5 = tk2dBatchedSprite3.spriteCollection != null && tk2dBatchedSprite3.spriteCollection.premultipliedAlpha;
					tk2dSpriteGeomGen.SetSpriteColors(array11, 0, num6, tk2dBatchedSprite3.color, flag5);
				}
				Matrix4x4 matrix4x = identity * tk2dBatchedSprite3.relativeMatrix;
				for (int k = 0; k < num6; k++)
				{
					Vector3 vector = Vector3.Scale(array8[k], tk2dBatchedSprite3.baseScale);
					vector = matrix4x.MultiplyPoint(vector);
					if (flag4)
					{
						vector.z = 0f;
					}
					array4[num4 + k] = vector;
					array6[num4 + k] = array9[k];
					if (flag3)
					{
						array7[num4 + k] = array10[k];
					}
					array5[num4 + k] = array11[k];
					if (flag)
					{
						array2[num4 + k] = tk2dBatchedSprite3.rotation * array12[k];
					}
					if (flag2)
					{
						Vector3 vector2 = new Vector3(array13[k].x, array13[k].y, array13[k].z);
						vector2 = tk2dBatchedSprite3.rotation * vector2;
						array3[num4 + k] = new Vector4(vector2.x, vector2.y, vector2.z, array13[k].w);
					}
				}
				list5.AddRange(array14);
				num4 += num6;
				num5++;
			}
		}
		if (list5 != null)
		{
			list.Add(material);
			list2.Add(list5);
		}
		if (this.mesh)
		{
			this.mesh.vertices = array4;
			this.mesh.uv = array6;
			if (flag3)
			{
				this.mesh.uv2 = array7;
			}
			this.mesh.colors32 = array5;
			if (flag)
			{
				this.mesh.normals = array2;
			}
			if (flag2)
			{
				this.mesh.tangents = array3;
			}
			this.mesh.subMeshCount = list2.Count;
			for (int l = 0; l < list2.Count; l++)
			{
				this.mesh.SetTriangles(list2[l].ToArray(), l);
			}
			this.mesh.RecalculateBounds();
		}
		base.GetComponent<Renderer>().sharedMaterials = list.ToArray();
	}

	private void BuildPhysicsMesh()
	{
		MeshCollider component = base.GetComponent<MeshCollider>();
		if (component != null)
		{
			if (base.GetComponent<Collider>() != component)
			{
				return;
			}
			if (!this.CheckFlag(tk2dStaticSpriteBatcher.Flags.GenerateCollider))
			{
				global::UnityEngine.Object.Destroy(component);
			}
		}
		EdgeCollider2D[] components = base.GetComponents<EdgeCollider2D>();
		if (!this.CheckFlag(tk2dStaticSpriteBatcher.Flags.GenerateCollider))
		{
			EdgeCollider2D[] array = components;
			for (int i = 0; i < array.Length; i++)
			{
				global::UnityEngine.Object.Destroy(array[i]);
			}
		}
		if (!this.CheckFlag(tk2dStaticSpriteBatcher.Flags.GenerateCollider))
		{
			return;
		}
		bool flag = this.CheckFlag(tk2dStaticSpriteBatcher.Flags.FlattenDepth);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		bool flag2 = true;
		foreach (tk2dBatchedSprite tk2dBatchedSprite in this.batchedSprites)
		{
			if (!tk2dBatchedSprite.IsDrawn)
			{
				break;
			}
			tk2dSpriteDefinition spriteDefinition = tk2dBatchedSprite.GetSpriteDefinition();
			bool flag3 = false;
			bool flag4 = false;
			switch (tk2dBatchedSprite.type)
			{
			case tk2dBatchedSprite.Type.Sprite:
				if (spriteDefinition != null && spriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Mesh)
				{
					flag3 = true;
				}
				if (spriteDefinition != null && spriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Box)
				{
					flag4 = true;
				}
				break;
			case tk2dBatchedSprite.Type.TiledSprite:
			case tk2dBatchedSprite.Type.SlicedSprite:
			case tk2dBatchedSprite.Type.ClippedSprite:
				flag4 = tk2dBatchedSprite.CheckFlag(tk2dBatchedSprite.Flags.Sprite_CreateBoxCollider);
				break;
			}
			if (flag3)
			{
				num += spriteDefinition.colliderIndicesFwd.Length;
				num2 += spriteDefinition.colliderVertices.Length;
				num3 += spriteDefinition.edgeCollider2D.Length;
				num3 += spriteDefinition.polygonCollider2D.Length;
			}
			else if (flag4)
			{
				num += 36;
				num2 += 8;
				num3++;
			}
			if (spriteDefinition.physicsEngine == tk2dSpriteDefinition.PhysicsEngine.Physics2D)
			{
				flag2 = false;
			}
		}
		if ((flag2 && num == 0) || (!flag2 && num3 == 0))
		{
			if (this.colliderMesh != null)
			{
				global::UnityEngine.Object.Destroy(this.colliderMesh);
				this.colliderMesh = null;
			}
			if (component != null)
			{
				global::UnityEngine.Object.Destroy(component);
			}
			EdgeCollider2D[] array = components;
			for (int i = 0; i < array.Length; i++)
			{
				global::UnityEngine.Object.Destroy(array[i]);
			}
			return;
		}
		if (flag2)
		{
			EdgeCollider2D[] array = components;
			for (int i = 0; i < array.Length; i++)
			{
				global::UnityEngine.Object.Destroy(array[i]);
			}
		}
		else
		{
			if (this.colliderMesh != null)
			{
				global::UnityEngine.Object.Destroy(this.colliderMesh);
			}
			if (component != null)
			{
				global::UnityEngine.Object.Destroy(component);
			}
		}
		if (flag2)
		{
			this.BuildPhysicsMesh3D(component, flag, num2, num);
			return;
		}
		this.BuildPhysicsMesh2D(components, num3);
	}

	private void BuildPhysicsMesh2D(EdgeCollider2D[] edgeColliders, int numEdgeColliders)
	{
		for (int i = numEdgeColliders; i < edgeColliders.Length; i++)
		{
			global::UnityEngine.Object.Destroy(edgeColliders[i]);
		}
		Vector2[] array = new Vector2[5];
		if (numEdgeColliders > edgeColliders.Length)
		{
			EdgeCollider2D[] array2 = new EdgeCollider2D[numEdgeColliders];
			int num = Mathf.Min(numEdgeColliders, edgeColliders.Length);
			for (int j = 0; j < num; j++)
			{
				array2[j] = edgeColliders[j];
			}
			for (int k = num; k < numEdgeColliders; k++)
			{
				array2[k] = base.gameObject.AddComponent<EdgeCollider2D>();
			}
			edgeColliders = array2;
		}
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m00 = this._scale.x;
		identity.m11 = this._scale.y;
		identity.m22 = this._scale.z;
		int num2 = 0;
		foreach (tk2dBatchedSprite tk2dBatchedSprite in this.batchedSprites)
		{
			if (!tk2dBatchedSprite.IsDrawn)
			{
				break;
			}
			tk2dSpriteDefinition spriteDefinition = tk2dBatchedSprite.GetSpriteDefinition();
			bool flag = false;
			bool flag2 = false;
			Vector3 vector = Vector3.zero;
			Vector3 vector2 = Vector3.zero;
			switch (tk2dBatchedSprite.type)
			{
			case tk2dBatchedSprite.Type.Sprite:
				if (spriteDefinition != null && spriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Mesh)
				{
					flag = true;
				}
				if (spriteDefinition != null && spriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Box)
				{
					flag2 = true;
					vector = spriteDefinition.colliderVertices[0];
					vector2 = spriteDefinition.colliderVertices[1];
				}
				break;
			case tk2dBatchedSprite.Type.TiledSprite:
			case tk2dBatchedSprite.Type.SlicedSprite:
			case tk2dBatchedSprite.Type.ClippedSprite:
				flag2 = tk2dBatchedSprite.CheckFlag(tk2dBatchedSprite.Flags.Sprite_CreateBoxCollider);
				if (flag2)
				{
					vector = tk2dBatchedSprite.CachedBoundsCenter;
					vector2 = tk2dBatchedSprite.CachedBoundsExtents;
				}
				break;
			}
			Matrix4x4 matrix4x = identity * tk2dBatchedSprite.relativeMatrix;
			if (flag)
			{
				foreach (tk2dCollider2DData tk2dCollider2DData in spriteDefinition.edgeCollider2D)
				{
					Vector2[] array5 = new Vector2[tk2dCollider2DData.points.Length];
					for (int n = 0; n < tk2dCollider2DData.points.Length; n++)
					{
						array5[n] = matrix4x.MultiplyPoint(tk2dCollider2DData.points[n]);
					}
					edgeColliders[num2].points = array5;
				}
				foreach (tk2dCollider2DData tk2dCollider2DData2 in spriteDefinition.polygonCollider2D)
				{
					Vector2[] array6 = new Vector2[tk2dCollider2DData2.points.Length + 1];
					for (int num3 = 0; num3 < tk2dCollider2DData2.points.Length; num3++)
					{
						array6[num3] = matrix4x.MultiplyPoint(tk2dCollider2DData2.points[num3]);
					}
					array6[tk2dCollider2DData2.points.Length] = array6[0];
					edgeColliders[num2].points = array6;
				}
				num2++;
			}
			else if (flag2)
			{
				Vector3 vector3 = vector - vector2;
				Vector3 vector4 = vector + vector2;
				array[0] = matrix4x.MultiplyPoint(new Vector2(vector3.x, vector3.y));
				array[1] = matrix4x.MultiplyPoint(new Vector2(vector4.x, vector3.y));
				array[2] = matrix4x.MultiplyPoint(new Vector2(vector4.x, vector4.y));
				array[3] = matrix4x.MultiplyPoint(new Vector2(vector3.x, vector4.y));
				array[4] = array[0];
				edgeColliders[num2].points = array;
				num2++;
			}
		}
	}

	private void BuildPhysicsMesh3D(MeshCollider meshCollider, bool flattenDepth, int numVertices, int numIndices)
	{
		if (meshCollider == null)
		{
			meshCollider = base.gameObject.AddComponent<MeshCollider>();
		}
		if (this.colliderMesh == null)
		{
			this.colliderMesh = new Mesh();
			this.colliderMesh.hideFlags = HideFlags.DontSave;
		}
		else
		{
			this.colliderMesh.Clear();
		}
		int num = 0;
		Vector3[] array = new Vector3[numVertices];
		int num2 = 0;
		int[] array2 = new int[numIndices];
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m00 = this._scale.x;
		identity.m11 = this._scale.y;
		identity.m22 = this._scale.z;
		foreach (tk2dBatchedSprite tk2dBatchedSprite in this.batchedSprites)
		{
			if (!tk2dBatchedSprite.IsDrawn)
			{
				break;
			}
			tk2dSpriteDefinition spriteDefinition = tk2dBatchedSprite.GetSpriteDefinition();
			bool flag = false;
			bool flag2 = false;
			Vector3 vector = Vector3.zero;
			Vector3 vector2 = Vector3.zero;
			switch (tk2dBatchedSprite.type)
			{
			case tk2dBatchedSprite.Type.Sprite:
				if (spriteDefinition != null && spriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Mesh)
				{
					flag = true;
				}
				if (spriteDefinition != null && spriteDefinition.colliderType == tk2dSpriteDefinition.ColliderType.Box)
				{
					flag2 = true;
					vector = spriteDefinition.colliderVertices[0];
					vector2 = spriteDefinition.colliderVertices[1];
				}
				break;
			case tk2dBatchedSprite.Type.TiledSprite:
			case tk2dBatchedSprite.Type.SlicedSprite:
			case tk2dBatchedSprite.Type.ClippedSprite:
				flag2 = tk2dBatchedSprite.CheckFlag(tk2dBatchedSprite.Flags.Sprite_CreateBoxCollider);
				if (flag2)
				{
					vector = tk2dBatchedSprite.CachedBoundsCenter;
					vector2 = tk2dBatchedSprite.CachedBoundsExtents;
				}
				break;
			}
			Matrix4x4 matrix4x = identity * tk2dBatchedSprite.relativeMatrix;
			if (flattenDepth)
			{
				matrix4x.m23 = 0f;
			}
			if (flag)
			{
				tk2dSpriteGeomGen.SetSpriteDefinitionMeshData(array, array2, num, num2, num, spriteDefinition, matrix4x, tk2dBatchedSprite.baseScale);
				num += spriteDefinition.colliderVertices.Length;
				num2 += spriteDefinition.colliderIndicesFwd.Length;
			}
			else if (flag2)
			{
				tk2dSpriteGeomGen.SetBoxMeshData(array, array2, num, num2, num, vector, vector2, matrix4x, tk2dBatchedSprite.baseScale);
				num += 8;
				num2 += 36;
			}
		}
		this.colliderMesh.vertices = array;
		this.colliderMesh.triangles = array2;
		meshCollider.sharedMesh = this.colliderMesh;
	}

	public bool UsesSpriteCollection(tk2dSpriteCollectionData spriteCollection)
	{
		return this.spriteCollection == spriteCollection;
	}

	public void ForceBuild()
	{
		this.Build();
	}

	public enum Flags
	{
		None,
		GenerateCollider,
		FlattenDepth,
		SortToCamera = 4
	}
}
