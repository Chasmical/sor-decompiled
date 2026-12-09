using System;
using UnityEngine;

namespace Pathfinding.Util
{
	public class Draw
	{
		public static readonly Draw Debug = new Draw
		{
			gizmos = false
		};

		public static readonly Draw Gizmos = new Draw
		{
			gizmos = true
		};

		private bool gizmos;

		private Matrix4x4 matrix = Matrix4x4.identity;

		private void SetColor(Color color)
		{
			if (this.gizmos && global::UnityEngine.Gizmos.color != color)
			{
				global::UnityEngine.Gizmos.color = color;
			}
		}

		public void Line(Vector3 a, Vector3 b, Color color)
		{
			this.SetColor(color);
			if (this.gizmos)
			{
				global::UnityEngine.Gizmos.DrawLine(this.matrix.MultiplyPoint3x4(a), this.matrix.MultiplyPoint3x4(b));
			}
			else
			{
				global::UnityEngine.Debug.DrawLine(this.matrix.MultiplyPoint3x4(a), this.matrix.MultiplyPoint3x4(b), color);
			}
		}

		public void CircleXZ(Vector3 center, float radius, Color color, float startAngle = 0f, float endAngle = 6.2831855f, int steps = 40)
		{
			while (startAngle > endAngle)
			{
				startAngle -= 6.2831855f;
			}
			Vector3 vector = new Vector3(Mathf.Cos(startAngle) * radius, 0f, Mathf.Sin(startAngle) * radius);
			for (int i = 0; i <= steps; i++)
			{
				Vector3 vector2 = new Vector3(Mathf.Cos(Mathf.Lerp(startAngle, endAngle, (float)i / (float)steps)) * radius, 0f, Mathf.Sin(Mathf.Lerp(startAngle, endAngle, (float)i / (float)steps)) * radius);
				this.Line(center + vector, center + vector2, color);
				vector = vector2;
			}
		}

		public void Cylinder(Vector3 position, Vector3 up, float height, float radius, Color color)
		{
			Vector3 normalized = Vector3.Cross(up, Vector3.one).normalized;
			this.matrix = Matrix4x4.TRS(position, Quaternion.LookRotation(normalized, up), new Vector3(radius, height, radius));
			this.CircleXZ(Vector3.zero, 1f, color, 0f, 6.2831855f, 40);
			if (height > 0f)
			{
				this.CircleXZ(Vector3.up, 1f, color, 0f, 6.2831855f, 40);
				this.Line(new Vector3(1f, 0f, 0f), new Vector3(1f, 1f, 0f), color);
				this.Line(new Vector3(-1f, 0f, 0f), new Vector3(-1f, 1f, 0f), color);
				this.Line(new Vector3(0f, 0f, 1f), new Vector3(0f, 1f, 1f), color);
				this.Line(new Vector3(0f, 0f, -1f), new Vector3(0f, 1f, -1f), color);
			}
			this.matrix = Matrix4x4.identity;
		}

		public void CrossXZ(Vector3 position, Color color, float size = 1f)
		{
			size *= 0.5f;
			this.Line(position - Vector3.right * size, position + Vector3.right * size, color);
			this.Line(position - Vector3.forward * size, position + Vector3.forward * size, color);
		}

		public void Bezier(Vector3 a, Vector3 b, Color color)
		{
			Vector3 vector = b - a;
			if (vector == Vector3.zero)
			{
				return;
			}
			Vector3 vector2 = Vector3.Cross(Vector3.up, vector);
			Vector3 vector3 = Vector3.Cross(vector, vector2).normalized;
			vector3 *= vector.magnitude * 0.1f;
			Vector3 vector4 = a + vector3;
			Vector3 vector5 = b + vector3;
			Vector3 vector6 = a;
			for (int i = 1; i <= 20; i++)
			{
				float num = (float)i / 20f;
				Vector3 vector7 = AstarSplines.CubicBezier(a, vector4, vector5, b, num);
				this.Line(vector6, vector7, color);
				vector6 = vector7;
			}
		}
	}
}
