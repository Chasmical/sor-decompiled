using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using UnityEngine;

namespace Light2D
{
	public static class Util
	{
		public static bool isTouchscreen
		{
			get
			{
				return false;
			}
		}

		public static void SafeIterateBackward<T>(this IList<T> list, Action<T> action)
		{
			for (int i = list.Count - 1; i >= 0; i--)
			{
				action(list[i]);
			}
		}

		public static void SafeIterateBackward<T>(this IList<T> list, Action<T, int> action)
		{
			for (int i = list.Count - 1; i >= 0; i--)
			{
				if (i < list.Count)
				{
					action(list[i], i);
				}
			}
		}

		public static void SafeIterateBackward<T>(this IEnumerable<T> enumerable, Action<T> action)
		{
			T[] array = enumerable.ToArray<T>();
			for (int i = array.Length - 1; i >= 0; i--)
			{
				action(array[i]);
			}
		}

		public static void SafeIterateBackward<T>(this IEnumerable<T> enumerable, Action<T, int> action)
		{
			T[] array = enumerable.ToArray<T>();
			for (int i = array.Length - 1; i >= 0; i--)
			{
				action(array[i], i);
			}
		}

		public static IEnumerable<T> ForEach<T>(this IEnumerable<T> enumerable, Action<T> action)
		{
			foreach (T t in enumerable)
			{
				action(t);
				yield return t;
			}
			IEnumerator<T> enumerator = null;
			yield break;
			yield break;
		}

		public static IEnumerable<T> ForEach<T>(this IEnumerable<T> enumerable, Action<T, int> action)
		{
			int i = 0;
			foreach (T t in enumerable)
			{
				action(t, i);
				yield return t;
				int num = i;
				i = num + 1;
			}
			IEnumerator<T> enumerator = null;
			yield break;
			yield break;
		}

		public static IEnumerable<T> GetComponentsInChildRecursive<T>(this GameObject root) where T : Component
		{
			return root.GetChildRecursive().SelectMany<GameObject, T>((GameObject go) => go.GetComponents<T>());
		}

		public static IEnumerable<GameObject> GetChildRecursive(this GameObject root)
		{
			foreach (object obj in root.transform)
			{
				Transform transform = (Transform)obj;
				GameObject cgo = transform.gameObject;
				yield return cgo;
				foreach (GameObject gameObject in cgo.GetChildRecursive())
				{
					yield return gameObject;
				}
				IEnumerator<GameObject> enumerator2 = null;
				cgo = null;
			}
			IEnumerator enumerator = null;
			yield break;
			yield break;
		}

		public static Rigidbody2D GetRigidbodyUnderCursor()
		{
			Collider2D collider2D = Physics2D.OverlapPoint(Util.GetMousePosInUnits());
			if (!(collider2D != null))
			{
				return null;
			}
			return collider2D.attachedRigidbody;
		}

		public static Vector2 GetMousePosInUnits()
		{
			Vector3 mousePosition = Input.mousePosition;
			Camera main = Camera.main;
			return main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, -main.transform.position.z));
		}

		public static Vector2 ScreenToWorld(Vector2 screen)
		{
			Camera main = Camera.main;
			return main.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -main.transform.position.z));
		}

		public static Vector2 WorldToScreen(Vector2 screen)
		{
			Camera main = Camera.main;
			return main.WorldToScreenPoint(new Vector3(screen.x, screen.y, -main.transform.position.z));
		}

		public static GameObject Instantiate(GameObject prefab)
		{
			return global::UnityEngine.Object.Instantiate<GameObject>(prefab);
		}

		public static T Instantiate<T>(GameObject prefab) where T : Component
		{
			return Util.Instantiate(prefab).GetComponent<T>();
		}

		public static T Instantiate<T>(GameObject prefab, Vector3 position, Quaternion rotation) where T : Component
		{
			return global::UnityEngine.Object.Instantiate<GameObject>(prefab, position, rotation).GetComponent<T>();
		}

		public static float ClampAngle(float angle)
		{
			angle = Mathf.Repeat(angle, 360f);
			if (angle > 180f)
			{
				angle -= 360f;
			}
			return angle;
		}

		public static float AngleZ(this Vector2 angle)
		{
			if (angle == Vector2.zero)
			{
				return 0f;
			}
			return Vector2.Angle(Vector2.up, angle) * Mathf.Sign(-angle.x);
		}

		public static float AngleZ(this Vector3 angle)
		{
			if (angle == Vector3.zero)
			{
				return 0f;
			}
			return Vector2.Angle(Vector2.up, angle) * Mathf.Sign(-angle.x);
		}

		public static float Proj(Vector2 vector, Vector2 onNormal)
		{
			return Vector2.Dot(vector, onNormal) * onNormal.magnitude;
		}

		public static float Cross(Vector2 lhs, Vector2 rhs)
		{
			return lhs.x * rhs.y - lhs.y * rhs.x;
		}

		public static void Destroy(global::UnityEngine.Object obj)
		{
			if (obj == null)
			{
				return;
			}
			if (obj is GameObject)
			{
				((GameObject)obj).transform.parent = null;
			}
			global::UnityEngine.Object.Destroy(obj);
		}

		public static T RandomElement<T>(this IList<T> coll)
		{
			int num = global::UnityEngine.Random.Range(0, coll.Count);
			return coll[num];
		}

		public static T RandomElement<T>(this T[] coll)
		{
			int num = global::UnityEngine.Random.Range(0, coll.Length);
			return coll[num];
		}

		public static Vector2 RotateZ(this Vector2 v, float angle)
		{
			float num = Mathf.Sin(angle * 0.017453292f);
			float num2 = Mathf.Cos(angle * 0.017453292f);
			float x = v.x;
			float y = v.y;
			return new Vector2(num2 * x - num * y, num2 * y + num * x);
		}

		public static Vector3 RotateZ(this Vector3 v, float angle)
		{
			float num = Mathf.Sin(angle);
			float num2 = Mathf.Cos(angle);
			float x = v.x;
			float y = v.y;
			return new Vector3(num2 * x - num * y, num2 * y + num * x, v.z);
		}

		public static Vector2 Rotate90(this Vector2 v)
		{
			return new Vector2(-v.y, v.x);
		}

		public static void Log(params object[] vals)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < vals.Length; i++)
			{
				if (i != 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(vals[i]);
			}
			Debug.Log(stringBuilder.ToString());
		}

		public static void Log(global::UnityEngine.Object context, params object[] vals)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < vals.Length; i++)
			{
				if (i != 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(vals[i]);
			}
			Debug.Log(stringBuilder.ToString(), context);
		}

		public static void LogArray<T>(IEnumerable<T> enumerable)
		{
			StringBuilder stringBuilder = new StringBuilder();
			T[] array = enumerable.ToArray<T>();
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(i);
				stringBuilder.Append(": ");
				stringBuilder.Append(array[i]);
				stringBuilder.AppendLine(";");
			}
			Debug.Log(stringBuilder.ToString());
		}

		public static List<Type> FindAllDerivedTypes<T>()
		{
			return Util.FindAllDerivedTypes<T>(Assembly.GetAssembly(typeof(T)));
		}

		public static List<Type> FindAllDerivedTypes<T>(Assembly assembly)
		{
			Type derivedType = typeof(T);
			return (from t in assembly.GetTypes()
				where t != derivedType && derivedType.IsAssignableFrom(t)
				select t).ToList<Type>();
		}

		public static Color Set(this Color color, int channel, float value)
		{
			color[channel] = value;
			return color;
		}

		public static Color WithAlpha(this Color color, float value)
		{
			color.a = value;
			return color;
		}

		public static Vector3 WithX(this Vector3 vec, float value)
		{
			vec.x = value;
			return vec;
		}

		public static Vector3 WithXY(this Vector3 vec, Vector2 xy)
		{
			vec.x = xy.x;
			vec.y = xy.y;
			return vec;
		}

		public static Vector3 WithXY(this Vector3 vec, float x, float y)
		{
			vec.x = x;
			vec.y = y;
			return vec;
		}

		public static Vector3 WithY(this Vector3 vec, float value)
		{
			vec.y = value;
			return vec;
		}

		public static Vector3 WithZ(this Vector3 vec, float value)
		{
			vec.z = value;
			return vec;
		}

		public static void Serialize<T>(string path, T obj) where T : class
		{
			using (FileStream fileStream = File.Create(path))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
				XmlTextWriter xmlTextWriter = new XmlTextWriter(fileStream, Encoding.UTF8);
				xmlSerializer.Serialize(xmlTextWriter, obj);
			}
		}

		public static byte[] Serialize<T>(T obj)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
				XmlTextWriter xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
				xmlSerializer.Serialize(xmlTextWriter, obj);
				array = memoryStream.ToArray();
			}
			return array;
		}

		public static T Deserialize<T>(string path) where T : class
		{
			T t;
			using (FileStream fileStream = File.OpenRead(path))
			{
				t = new XmlSerializer(typeof(T)).Deserialize(fileStream) as T;
			}
			return t;
		}

		public static T Deserialize<T>(byte[] data)
		{
			T t;
			try
			{
				using (MemoryStream memoryStream = new MemoryStream(data))
				{
					t = (T)((object)new XmlSerializer(typeof(T)).Deserialize(memoryStream));
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
				t = default(T);
			}
			return t;
		}

		public static int IndexOfMin<T>(this List<T> list, Func<T, float> pred)
		{
			int num = -1;
			float num2 = float.MaxValue;
			for (int i = 0; i < list.Count; i++)
			{
				T t = list[i];
				float num3 = pred(t);
				if (num3 < num2)
				{
					num = i;
					num2 = num3;
				}
			}
			return num;
		}

		public static T MinBy<T>(this IEnumerable<T> list, Func<T, float> pred)
		{
			T t = default(T);
			float num = float.MaxValue;
			bool flag = true;
			foreach (T t2 in list)
			{
				float num2 = pred(t2);
				if (num2 < num)
				{
					t = t2;
					num = num2;
				}
				flag = false;
			}
			if (flag)
			{
				throw new ArgumentException();
			}
			return t;
		}

		public static T MinByOrDefault<T>(this IEnumerable<T> list, Func<T, float> pred)
		{
			T t = default(T);
			float num = float.MaxValue;
			bool flag = true;
			foreach (T t2 in list)
			{
				float num2 = pred(t2);
				if (num2 < num)
				{
					t = t2;
					num = num2;
				}
				flag = false;
			}
			if (flag)
			{
				return default(T);
			}
			return t;
		}

		public static Vector2 NearestPointOnLine(this Vector2 c, Vector2 a, Vector2 b)
		{
			Vector2 normalized = (a - b).normalized;
			return b + normalized * Vector2.Dot(normalized, c - b);
		}

		public static float DistToLine(this Vector2 c, Vector2 a, Vector2 b)
		{
			Vector2 normalized = new Vector2(b.y - a.y, a.x - b.x).normalized;
			Vector2 vector = c - a;
			return Vector2.Dot(normalized, vector);
		}

		public static bool GetTouchByFingerId(int fingerId, out Touch resultTouch)
		{
			if (fingerId == -1)
			{
				resultTouch = default(Touch);
				return false;
			}
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.fingerId == fingerId)
				{
					resultTouch = touch;
					return true;
				}
			}
			resultTouch = default(Touch);
			return false;
		}

		public static float ClampAngle(float angle, float min, float max)
		{
			angle = Mathf.Repeat(angle, 360f);
			min = Mathf.Repeat(min, 360f);
			max = Mathf.Repeat(max, 360f);
			if (min > max)
			{
				if (angle > min || angle < max)
				{
					return angle;
				}
				if (angle <= (min + max) / 2f)
				{
					return max;
				}
				return min;
			}
			else
			{
				if (angle > min && angle < max)
				{
					return angle;
				}
				if (angle >= min)
				{
					return max;
				}
				return min;
			}
		}

		public static int Hash<T>(T v1, T v2, T v3, T v4)
		{
			return (((23 * 31 + v1.GetHashCode()) * 31 + v2.GetHashCode()) * 31 + v3.GetHashCode()) * 31 + v4.GetHashCode();
		}

		public static int Hash<T>(T v1, T v2, T v3)
		{
			return ((23 * 31 + v1.GetHashCode()) * 31 + v2.GetHashCode()) * 31 + v3.GetHashCode();
		}

		public static int Hash<T>(T v1, T v2)
		{
			return (23 * 31 + v1.GetHashCode()) * 31 + v2.GetHashCode();
		}

		public static int Hash<T>(params T[] els)
		{
			int num = 23;
			for (int i = 0; i < els.Length; i++)
			{
				num = num * 31 + els[i].GetHashCode();
			}
			return num;
		}

		public static Vector4 Div(this Vector4 vec, Vector4 div)
		{
			return new Vector4(vec.x / div.x, vec.y / div.y, vec.z / div.z, vec.w / div.w);
		}

		public static Vector3 Div(this Vector3 vec, Vector3 div)
		{
			return new Vector3(vec.x / div.x, vec.y / div.y, vec.z / div.z);
		}

		public static Vector2 Div(this Vector2 vec, Vector2 div)
		{
			return new Vector2(vec.x / div.x, vec.y / div.y);
		}

		public static Vector4 Mul(this Vector4 v1, Vector4 v2)
		{
			return Vector4.Scale(v1, v2);
		}

		public static Vector3 Mul(this Vector3 v1, Vector3 v2)
		{
			return Vector3.Scale(v1, v2);
		}

		public static Vector2 Mul(this Vector2 v1, Vector2 v2)
		{
			return Vector2.Scale(v1, v2);
		}

		public static float DecodeFloatRGBA(Vector3 enc)
		{
			enc = new Vector3((float)((byte)(enc.x * 254f)), (float)((byte)(enc.y * 254f)), (float)((byte)(enc.z * 254f))) / 255f;
			Vector4 vector = new Vector4(1f, 0.003921569f, 1.53787E-05f);
			return Vector3.Dot(enc, vector);
		}

		public static Vector4 EncodeFloatRGBA(float v)
		{
			Vector3 vector = new Vector3(1f, 255f, 65025f) * v;
			vector = new Vector3(vector.x - Mathf.Floor(vector.x), vector.y - Mathf.Floor(vector.y), vector.z - Mathf.Floor(vector.z));
			return vector;
		}

		public static bool FastEquals(this Matrix4x4 m1, Matrix4x4 m2)
		{
			return m1.m00 == m2.m00 && m1.m01 == m2.m01 && m1.m02 == m2.m02 && m1.m03 == m2.m03 && m1.m10 == m2.m10 && m1.m11 == m2.m11 && m1.m12 == m2.m12 && m1.m13 == m2.m13 && m1.m20 == m2.m20 && m1.m21 == m2.m21 && m1.m22 == m2.m22 && m1.m23 == m2.m23 && m1.m30 == m2.m30 && m1.m31 == m2.m31 && m1.m32 == m2.m32 && m1.m33 == m2.m33;
		}

		public static bool Equals(this Color32 col1, Color32 col2)
		{
			return col1.r == col2.r && col1.g == col2.g && col1.b == col2.b && col1.a == col2.a;
		}
	}
}
