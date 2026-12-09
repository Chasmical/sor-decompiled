using System;
using UnityEngine;

namespace Pathfinding
{
	public class GraphUpdateShape
	{
		private Vector3[] _points;

		private Vector3[] _convexPoints;

		private bool _convex;

		private Vector3 right = Vector3.right;

		private Vector3 forward = Vector3.forward;

		private Vector3 up = Vector3.up;

		private Vector3 origin;

		public float minimumHeight;

		public GraphUpdateShape()
		{
		}

		public GraphUpdateShape(Vector3[] points, bool convex, Matrix4x4 matrix, float minimumHeight)
		{
			this.convex = convex;
			this.points = points;
			this.origin = matrix.MultiplyPoint3x4(Vector3.zero);
			this.right = matrix.MultiplyPoint3x4(Vector3.right) - this.origin;
			this.up = matrix.MultiplyPoint3x4(Vector3.up) - this.origin;
			this.forward = matrix.MultiplyPoint3x4(Vector3.forward) - this.origin;
			this.minimumHeight = minimumHeight;
		}

		public Vector3[] points
		{
			get
			{
				return this._points;
			}
			set
			{
				this._points = value;
				if (this.convex)
				{
					this.CalculateConvexHull();
				}
			}
		}

		public bool convex
		{
			get
			{
				return this._convex;
			}
			set
			{
				if (this._convex != value && value)
				{
					this.CalculateConvexHull();
				}
				this._convex = value;
			}
		}

		private void CalculateConvexHull()
		{
			this._convexPoints = ((this.points == null) ? null : Polygon.ConvexHullXZ(this.points));
		}

		public Bounds GetBounds()
		{
			return GraphUpdateShape.GetBounds((!this.convex) ? this.points : this._convexPoints, this.right, this.up, this.forward, this.origin, this.minimumHeight);
		}

		public static Bounds GetBounds(Vector3[] points, Matrix4x4 matrix, float minimumHeight)
		{
			Vector3 vector = matrix.MultiplyPoint3x4(Vector3.zero);
			Vector3 vector2 = matrix.MultiplyPoint3x4(Vector3.right) - vector;
			Vector3 vector3 = matrix.MultiplyPoint3x4(Vector3.up) - vector;
			Vector3 vector4 = matrix.MultiplyPoint3x4(Vector3.forward) - vector;
			return GraphUpdateShape.GetBounds(points, vector2, vector3, vector4, vector, minimumHeight);
		}

		private static Bounds GetBounds(Vector3[] points, Vector3 right, Vector3 up, Vector3 forward, Vector3 origin, float minimumHeight)
		{
			if (points == null || points.Length == 0)
			{
				return default(Bounds);
			}
			float num = points[0].y;
			float num2 = points[0].y;
			for (int i = 0; i < points.Length; i++)
			{
				num = Mathf.Min(num, points[i].y);
				num2 = Mathf.Max(num2, points[i].y);
			}
			float num3 = Mathf.Max(minimumHeight - (num2 - num), 0f) * 0.5f;
			num -= num3;
			num2 += num3;
			Vector3 vector = right * points[0].x + up * points[0].y + forward * points[0].z;
			Vector3 vector2 = vector;
			for (int j = 0; j < points.Length; j++)
			{
				Vector3 vector3 = right * points[j].x + forward * points[j].z;
				Vector3 vector4 = vector3 + up * num;
				Vector3 vector5 = vector3 + up * num2;
				vector = Vector3.Min(vector, vector4);
				vector = Vector3.Min(vector, vector5);
				vector2 = Vector3.Max(vector2, vector4);
				vector2 = Vector3.Max(vector2, vector5);
			}
			return new Bounds((vector + vector2) * 0.5f + origin, vector2 - vector);
		}

		public bool Contains(GraphNode node)
		{
			return this.Contains((Vector3)node.position);
		}

		public bool Contains(Vector3 point)
		{
			point -= this.origin;
			Vector3 vector = new Vector3(Vector3.Dot(point, this.right), 0f, Vector3.Dot(point, this.forward));
			if (!this.convex)
			{
				return this._points != null && Polygon.ContainsPointXZ(this._points, vector);
			}
			if (this._convexPoints == null)
			{
				return false;
			}
			int i = 0;
			int num = this._convexPoints.Length - 1;
			while (i < this._convexPoints.Length)
			{
				if (VectorMath.RightOrColinearXZ(this._convexPoints[i], this._convexPoints[num], vector))
				{
					return false;
				}
				num = i;
				i++;
			}
			return true;
		}
	}
}
