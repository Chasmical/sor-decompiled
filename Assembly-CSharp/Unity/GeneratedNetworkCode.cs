using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

namespace Unity
{
	[StructLayout(LayoutKind.Auto, CharSet = CharSet.Auto)]
	public class GeneratedNetworkCode
	{
		public static void _ReadStructSyncListLongWrapper_None(NetworkReader reader, SyncListLongWrapper instance)
		{
			ushort num = reader.ReadUInt16();
			instance.Clear();
			for (ushort num2 = 0; num2 < num; num2 += 1)
			{
				instance.AddInternal(instance.DeserializeItem(reader));
			}
		}

		public static void _WriteStructSyncListLongWrapper_None(NetworkWriter writer, SyncListLongWrapper value)
		{
			ushort count = value.Count;
			writer.Write(count);
			for (ushort num = 0; num < count; num += 1)
			{
				value.SerializeItem(writer, value.GetItem((int)num));
			}
		}

		public static Vector2[] _ReadArrayVector2_None(NetworkReader reader)
		{
			int num = (int)reader.ReadUInt16();
			if (num == 0)
			{
				return new Vector2[0];
			}
			Vector2[] array = new Vector2[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = reader.ReadVector2();
			}
			return array;
		}

		public static int[] _ReadArrayInt32_None(NetworkReader reader)
		{
			int num = (int)reader.ReadUInt16();
			if (num == 0)
			{
				return new int[0];
			}
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = (int)reader.ReadPackedUInt32();
			}
			return array;
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static string[] _ReadArrayString_None(NetworkReader reader)
		{
			int num = (int)reader.ReadUInt16();
			if (num == 0)
			{
				return new string[0];
			}
			string[] array = new string[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = reader.ReadString();
			}
			return array;
		}

		public static bool[] _ReadArrayBoolean_None(NetworkReader reader)
		{
			int num = (int)reader.ReadUInt16();
			if (num == 0)
			{
				return new bool[0];
			}
			bool[] array = new bool[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = reader.ReadBoolean();
			}
			return array;
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static NetworkInstanceId[] _ReadArrayNetworkInstanceId_None(NetworkReader reader)
		{
			int num = (int)reader.ReadUInt16();
			if (num == 0)
			{
				return new NetworkInstanceId[0];
			}
			NetworkInstanceId[] array = new NetworkInstanceId[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = reader.ReadNetworkId();
			}
			return array;
		}

		public static void _WriteArrayNetworkInstanceId_None(NetworkWriter writer, NetworkInstanceId[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayNetworkInstanceId_None(NetworkWriter writer, NetworkInstanceId[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static short[] _ReadArrayInt16_None(NetworkReader reader)
		{
			int num = (int)reader.ReadUInt16();
			if (num == 0)
			{
				return new short[0];
			}
			short[] array = new short[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = (short)reader.ReadPackedUInt32();
			}
			return array;
		}

		public static void _WriteArrayInt16_None(NetworkWriter writer, short[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayVector2_None(NetworkWriter writer, Vector2[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static wallMaterialType[] _ReadArraywallMaterialType_None(NetworkReader reader)
		{
			int num = (int)reader.ReadUInt16();
			if (num == 0)
			{
				return new wallMaterialType[0];
			}
			wallMaterialType[] array = new wallMaterialType[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = (wallMaterialType)reader.ReadInt32();
			}
			return array;
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArraywallMaterialType_None(NetworkWriter writer, wallMaterialType[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write((int)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArraywallMaterialType_None(NetworkWriter writer, wallMaterialType[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write((int)value[(int)num2]);
				num2 += 1;
			}
		}

		public static floorMaterialType[] _ReadArrayfloorMaterialType_None(NetworkReader reader)
		{
			int num = (int)reader.ReadUInt16();
			if (num == 0)
			{
				return new floorMaterialType[0];
			}
			floorMaterialType[] array = new floorMaterialType[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = (floorMaterialType)reader.ReadInt32();
			}
			return array;
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayfloorMaterialType_None(NetworkWriter writer, floorMaterialType[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write((int)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static float[] _ReadArraySingle_None(NetworkReader reader)
		{
			int num = (int)reader.ReadUInt16();
			if (num == 0)
			{
				return new float[0];
			}
			float[] array = new float[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = reader.ReadSingle();
			}
			return array;
		}

		public static void _WriteArraySingle_None(NetworkWriter writer, float[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArraySingle_None(NetworkWriter writer, float[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayString_None(NetworkWriter writer, string[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayInt32_None(NetworkWriter writer, int[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.WritePackedUInt32((uint)value[(int)num2]);
				num2 += 1;
			}
		}

		public static void _WriteArrayBoolean_None(NetworkWriter writer, bool[] value)
		{
			if (value == null)
			{
				writer.Write(0);
				return;
			}
			ushort num = (ushort)value.Length;
			writer.Write(num);
			ushort num2 = 0;
			while ((int)num2 < value.Length)
			{
				writer.Write(value[(int)num2]);
				num2 += 1;
			}
		}
	}
}
