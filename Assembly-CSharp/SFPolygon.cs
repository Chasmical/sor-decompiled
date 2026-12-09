using System;
using System.Collections.Generic;
using UnityEngine;

public class SFPolygon : MonoBehaviour
{
	private Transform _t;

	private Rect _bounds;

	private Rect _worldBounds;

	[SerializeField]
	private Vector2[] _verts = new Vector2[3];

	public bool _looped;

	public LayerMask _shadowLayers = -1;

	public float _lightPenetration;

	public float _opacity = 1f;

	public static List<SFPolygon> _polygons = new List<SFPolygon>();

	public Matrix4x4 _GetMatrix()
	{
		if (!this._t)
		{
			this._t = base.transform;
		}
		return this._t.localToWorldMatrix;
	}

	public void _UpdateBounds()
	{
		Vector2 vector = this._verts[0];
		float num2;
		float num = (num2 = vector.x);
		float num4;
		float num3 = (num4 = vector.y);
		for (int i = 1; i < this._verts.Length; i++)
		{
			Vector2 vector2 = this._verts[i];
			num2 = Mathf.Min(vector2.x, num2);
			num = Mathf.Max(vector2.x, num);
			num4 = Mathf.Min(vector2.y, num4);
			num3 = Mathf.Max(vector2.y, num3);
		}
		this._bounds = Rect.MinMaxRect(num2, num4, num, num3);
	}

	public Rect _WorldBounds
	{
		get
		{
			return this._worldBounds;
		}
	}

	public void _CacheWorldBounds()
	{
		if (!this._t)
		{
			this._t = base.transform;
		}
		this._worldBounds = SFRenderer._TransformRect(this._t.localToWorldMatrix, this._bounds);
	}

	public Vector2[] verts
	{
		get
		{
			return this._verts;
		}
		set
		{
			this._verts = value;
			this._UpdateBounds();
		}
	}

	public bool looped
	{
		get
		{
			return this._looped;
		}
		set
		{
			this._looped = value;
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

	public float lightPenetration
	{
		get
		{
			return this._lightPenetration;
		}
		set
		{
			this._lightPenetration = value;
		}
	}

	public float opacity
	{
		get
		{
			return this._opacity;
		}
		set
		{
			this._opacity = value;
		}
	}

	private void OnEnable()
	{
		SFPolygon._polygons.Add(this);
	}

	private void OnDisable()
	{
		SFPolygon._polygons.Remove(this);
	}

	private void Start()
	{
		this._UpdateBounds();
	}

	public void _CopyVertsFromCollider()
	{
		PolygonCollider2D component = base.GetComponent<PolygonCollider2D>();
		if (component)
		{
			this.looped = true;
			Vector2[] points = component.points;
			for (int i = 0; i < points.Length; i++)
			{
				points[i] += component.offset;
			}
			this.verts = points;
			this._FlipInsideOut();
		}
		else
		{
			this.looped = true;
			this.verts = new Vector2[]
			{
				new Vector2(1f, 1f),
				new Vector2(1f, -1f),
				new Vector2(-1f, -1f),
				new Vector2(-1f, 1f)
			};
		}
	}

	public void _FlipInsideOut()
	{
		Array.Reverse(this.verts);
	}
}
