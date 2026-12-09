using System;
using UnityEngine;

namespace Light2D
{
	[Serializable]
	public struct Point2 : IEquatable<Point2>
	{
		public int x;

		public int y;

		public Point2(int x, int y)
		{
			this.x = x;
			this.y = y;
		}

		public bool Equals(Point2 other)
		{
			return this.x == other.x && this.y == other.y;
		}

		public override bool Equals(object obj)
		{
			return obj != null && obj is Point2 && this.Equals((Point2)obj);
		}

		public override int GetHashCode()
		{
			return (this.x * 397) ^ this.y;
		}

		public static bool operator ==(Point2 left, Point2 right)
		{
			return left.Equals(right);
		}

		public static bool operator !=(Point2 left, Point2 right)
		{
			return !left.Equals(right);
		}

		public static implicit operator Vector2(Point2 p)
		{
			return new Vector2((float)p.x, (float)p.y);
		}

		public static implicit operator Vector3(Point2 p)
		{
			return new Vector2((float)p.x, (float)p.y);
		}

		public static Point2 Floor(Vector2 v)
		{
			return new Point2((int)v.x, (int)v.y);
		}

		public static Point2 Round(Vector2 v)
		{
			return new Point2(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y));
		}

		public static Point2 Floor(float x, float y)
		{
			return new Point2((int)x, (int)y);
		}

		public static Point2 Round(float x, float y)
		{
			return new Point2(Mathf.RoundToInt(x), Mathf.RoundToInt(y));
		}

		public static Point2 operator +(Point2 first, Point2 second)
		{
			return new Point2(first.x + second.x, first.y + second.y);
		}

		public static Point2 operator -(Point2 first, Point2 second)
		{
			return new Point2(first.x - second.x, first.y - second.y);
		}

		public static Vector2 operator +(Point2 first, Vector2 second)
		{
			return new Vector2((float)first.x + second.x, (float)first.y + second.y);
		}

		public static Vector2 operator -(Point2 first, Vector2 second)
		{
			return new Vector2((float)first.x - second.x, (float)first.y - second.y);
		}

		public static Point2 operator *(Point2 p, int mul)
		{
			return new Point2(p.x * mul, p.y * mul);
		}

		public static Point2 operator /(Point2 p, int div)
		{
			return new Point2(p.x / div, p.y / div);
		}

		public static Vector2 operator *(Point2 p, float mul)
		{
			return new Vector2((float)p.x * mul, (float)p.y * mul);
		}

		public static Vector2 operator /(Point2 p, float div)
		{
			return new Vector2((float)p.x / div, (float)p.y / div);
		}

		public static Point2 one
		{
			get
			{
				return new Point2(1, 1);
			}
		}

		public static Point2 zero
		{
			get
			{
				return new Point2(0, 0);
			}
		}

		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"(",
				this.x.ToString(),
				", ",
				this.y.ToString(),
				")"
			});
		}
	}
}
