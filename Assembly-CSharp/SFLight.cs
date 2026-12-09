using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SFLight : MonoBehaviour
{
	[Tooltip("The radius of the light source. Larger lights cast softer shadows.")]
	public float _radius = 0.5f;

	[Tooltip("The brightness of the light. (Ignored when using non-linear light blending.) Allows for colors brighter than 1.0 in HDR lighting situations.")]
	public float _intensity = 1f;

	[Tooltip("The color of the light.")]
	public Color _color = Color.white;

	[Tooltip("The shape of the light.")]
	public Texture2D _cookieTexture;

	[Tooltip("Which layers cast shadows.")]
	public LayerMask _shadowLayers = -1;

	[Tooltip("Allows the light cookie to move off the light plane. Use gently as it can cause shadows to look weird.")]
	public bool _parallaxLight;

	private RectTransform _rt;

	public static List<SFLight> _lights = new List<SFLight>();

	private Rect _cullBounds;

	private static int GROWTH_NUM = 4;

	private static int GROWTH_DENOM = 3;

	private static SFLight.VertexArray[] vertexArrays = new SFLight.VertexArray[40];

	public float radius
	{
		get
		{
			return this._radius;
		}
		set
		{
			this._radius = value;
		}
	}

	public float intensity
	{
		get
		{
			return this._intensity;
		}
		set
		{
			this._intensity = value;
		}
	}

	public Color color
	{
		get
		{
			return this._color;
		}
		set
		{
			this._color = value;
		}
	}

	public Texture2D cookieTexture
	{
		get
		{
			return this._cookieTexture;
		}
		set
		{
			this._cookieTexture = value;
		}
	}

	public LayerMask shadowLayers
	{
		get
		{
			return this._shadowLayers;
		}
		set
		{
			this._shadowLayers = value;
		}
	}

	public bool parallaxLight
	{
		get
		{
			return this._parallaxLight;
		}
		set
		{
			this._parallaxLight = value;
		}
	}

	private void OnEnable()
	{
		SFLight._lights.Add(this);
	}

	private void OnDisable()
	{
		SFLight._lights.Remove(this);
	}

	public Rect _bounds
	{
		get
		{
			return this._rt.rect;
		}
	}

	public Matrix4x4 _ModelMatrix(bool forceProjection)
	{
		if (!this._rt)
		{
			this._rt = base.GetComponent<RectTransform>();
		}
		Matrix4x4 localToWorldMatrix = this._rt.localToWorldMatrix;
		if (!this._parallaxLight || forceProjection)
		{
			localToWorldMatrix.SetRow(2, new Vector4(0f, 0f, 1f, 0f));
		}
		return localToWorldMatrix;
	}

	public Matrix4x4 _CookieMatrix()
	{
		if (!this._rt)
		{
			this._rt = base.GetComponent<RectTransform>();
		}
		Vector2 vector = this._rt.sizeDelta / 2f;
		Vector2 vector2 = Vector2.one - 2f * this._rt.pivot;
		Matrix4x4 identity = Matrix4x4.identity;
		identity.SetRow(0, new Vector4(vector.x, 0f, 0f, vector2.x * vector.x));
		identity.SetRow(1, new Vector4(0f, vector.y, 0f, vector2.y * vector.y));
		return identity;
	}

	private static Rect Union(Rect r1, Rect r2)
	{
		return Rect.MinMaxRect(Mathf.Min(r1.xMin, r2.xMin), Mathf.Min(r1.yMin, r2.yMin), Mathf.Max(r1.xMax, r2.xMax), Mathf.Max(r1.yMax, r2.yMax));
	}

	private static Rect QuadrantCull(Rect cull, Matrix4x4 mvp, Rect r)
	{
		if (!SFRenderer._FastCull(mvp, r))
		{
			return cull;
		}
		return SFLight.Union(cull, r);
	}

	public Rect _CullBounds
	{
		get
		{
			return this._cullBounds;
		}
	}

	public Rect _CalcCullBounds(Matrix4x4 vpMatrix)
	{
		Matrix4x4 matrix4x = this._ModelMatrix(true);
		Matrix4x4 matrix4x2 = vpMatrix * matrix4x;
		Rect rect = new Rect(-this._radius, -this._radius, 2f * this._radius, 2f * this._radius);
		Rect rect2 = this._rt.rect;
		Rect rect3 = rect;
		rect3 = SFLight.QuadrantCull(rect3, matrix4x2, Rect.MinMaxRect(rect2.xMin, rect2.yMin, rect.xMax, rect.yMax));
		rect3 = SFLight.QuadrantCull(rect3, matrix4x2, Rect.MinMaxRect(rect.xMin, rect2.yMin, rect2.xMax, rect.yMax));
		rect3 = SFLight.QuadrantCull(rect3, matrix4x2, Rect.MinMaxRect(rect2.xMin, rect.yMin, rect.xMax, rect2.yMax));
		rect3 = SFLight.QuadrantCull(rect3, matrix4x2, Rect.MinMaxRect(rect.xMin, rect.yMin, rect2.xMax, rect2.yMax));
		return this._cullBounds = SFRenderer._TransformRect(matrix4x, rect3);
	}

	private SFLight.VertexArray GetVertexArray(int segments)
	{
		int num = 0;
		int num2 = 4;
		while (segments > num2)
		{
			num2 = num2 * SFLight.GROWTH_NUM / SFLight.GROWTH_DENOM;
			num++;
		}
		if (num >= SFLight.vertexArrays.Length)
		{
			Debug.LogError("SFSS: Maximum vertexes per light exceeded. (" + num2.ToString() + ")");
			return null;
		}
		if (SFLight.vertexArrays[num] == null)
		{
			SFLight.vertexArrays[num] = new SFLight.VertexArray(num2);
		}
		return SFLight.vertexArrays[num];
	}

	public Mesh _BuildShadowMesh(Mesh mesh, List<SFPolygon> polys, float minLightPenetration)
	{
		int num = 0;
		for (int i = 0; i < polys.Count; i++)
		{
			if ((polys[i].shadowLayers & this.shadowLayers) != 0)
			{
				SFPolygon sfpolygon = polys[i];
				num += sfpolygon.verts.Length - (sfpolygon.looped ? 0 : 1);
			}
		}
		SFLight.VertexArray vertexArray = this.GetVertexArray(num);
		Vector3[] verts = vertexArray.verts;
		Vector4[] tangents = vertexArray.tangents;
		Vector2[] uvs = vertexArray.uvs;
		int[] tris = vertexArray.tris;
		if (num == 0 || vertexArray.capacity == 0)
		{
			return null;
		}
		if (!this._rt)
		{
			this._rt = base.GetComponent<RectTransform>();
		}
		Matrix4x4 worldToLocalMatrix = this._rt.worldToLocalMatrix;
		int num2 = 0;
		for (int j = 0; j < polys.Count; j++)
		{
			SFPolygon sfpolygon2 = polys[j];
			if ((sfpolygon2.shadowLayers & this.shadowLayers) != 0)
			{
				Matrix4x4 matrix4x = sfpolygon2._GetMatrix();
				Matrix4x4 matrix4x2 = worldToLocalMatrix * matrix4x;
				bool flag = SFLight.Det2x3(matrix4x) < 0f;
				float num3 = Mathf.Max(sfpolygon2._lightPenetration, minLightPenetration);
				Vector3 vector = new Vector3(this._radius, num3, sfpolygon2._opacity);
				Vector2[] verts2 = sfpolygon2.verts;
				int num4;
				Vector2 vector2;
				if (sfpolygon2.looped)
				{
					num4 = 0;
					vector2 = SFLight.Transform(matrix4x2, verts2[verts2.Length - 1]);
				}
				else
				{
					num4 = 1;
					vector2 = SFLight.Transform(matrix4x2, verts2[0]);
				}
				for (int k = num4; k < verts2.Length; k++)
				{
					Vector2 vector3 = SFLight.Transform(matrix4x2, verts2[k]);
					Vector4 vector4 = (flag ? new Vector4(vector3.x, vector3.y, vector2.x, vector2.y) : new Vector4(vector2.x, vector2.y, vector3.x, vector3.y));
					verts[num2 * 4] = vector;
					tangents[num2 * 4] = vector4;
					uvs[num2 * 4] = new Vector2(0f, 0f);
					verts[num2 * 4 + 1] = vector;
					tangents[num2 * 4 + 1] = vector4;
					uvs[num2 * 4 + 1] = new Vector2(1f, 0f);
					verts[num2 * 4 + 2] = vector;
					tangents[num2 * 4 + 2] = vector4;
					uvs[num2 * 4 + 2] = new Vector2(0f, 1f);
					verts[num2 * 4 + 3] = vector;
					tangents[num2 * 4 + 3] = vector4;
					uvs[num2 * 4 + 3] = new Vector2(1f, 1f);
					tris[num2 * 6] = num2 * 4;
					tris[num2 * 6 + 1] = num2 * 4 + 1;
					tris[num2 * 6 + 2] = num2 * 4 + 2;
					tris[num2 * 6 + 3] = num2 * 4 + 1;
					tris[num2 * 6 + 4] = num2 * 4 + 3;
					tris[num2 * 6 + 5] = num2 * 4 + 2;
					num2++;
					vector2 = vector3;
				}
			}
		}
		for (int l = 6 * num; l < 6 * vertexArray.size; l++)
		{
			vertexArray.tris[l] = 0;
		}
		mesh.vertices = verts;
		mesh.tangents = tangents;
		mesh.uv = uvs;
		mesh.triangles = tris;
		vertexArray.size = num;
		return mesh;
	}

	private static float Det2x3(Matrix4x4 m)
	{
		return m[0] * m[5] - m[1] * m[4];
	}

	private static Vector2 Transform(Matrix4x4 m, Vector2 p)
	{
		return new Vector2(p.x * m[0] + p.y * m[4] + m[12], p.x * m[1] + p.y * m[5] + m[13]);
	}

	private class VertexArray
	{
		public int capacity;

		public int size;

		public Vector3[] verts;

		public Vector4[] tangents;

		public Vector2[] uvs;

		public int[] tris;

		public VertexArray(int segments)
		{
			this.capacity = segments;
			this.size = 0;
			this.verts = new Vector3[segments * 4];
			this.tangents = new Vector4[segments * 4];
			this.uvs = new Vector2[segments * 4];
			this.tris = new int[segments * 6];
		}
	}
}
