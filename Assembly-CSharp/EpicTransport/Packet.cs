using System;

namespace EpicTransport
{
	public struct Packet
	{
		public const int headerSize = 9;

		public int id;

		public int fragment;

		public bool moreFragments;

		public byte[] data;

		public int size
		{
			get
			{
				return 9 + this.data.Length;
			}
		}

		public byte[] ToBytes()
		{
			byte[] array = new byte[this.size];
			array[0] = (byte)this.id;
			array[1] = (byte)(this.id >> 8);
			array[2] = (byte)(this.id >> 16);
			array[3] = (byte)(this.id >> 24);
			array[4] = (byte)this.fragment;
			array[5] = (byte)(this.fragment >> 8);
			array[6] = (byte)(this.fragment >> 16);
			array[7] = (byte)(this.fragment >> 24);
			array[8] = (this.moreFragments ? 1 : 0);
			Array.Copy(this.data, 0, array, 9, this.data.Length);
			return array;
		}

		public void FromBytes(ArraySegment<byte> array)
		{
			this.id = BitConverter.ToInt32(array.AsSpan<byte>());
			this.fragment = BitConverter.ToInt32(array.AsSpan<byte>(4));
			byte[] array2 = array.Array;
			byte? b = ((array2 != null) ? new byte?(array2[array.Offset + 8]) : null);
			int? num = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
			int num2 = 1;
			this.moreFragments = (num.GetValueOrDefault() == num2) & (num != null);
			this.data = new byte[array.Count - 9];
			ArraySegment<byte> arraySegment = array;
			arraySegment.Slice(9, arraySegment.Count - 9).CopyTo(this.data, 0);
		}
	}
}
