using System;
using System.Diagnostics;
using System.Text;

namespace Epic.OnlineServices
{
	[DebuggerDisplay("{ToString()}")]
	public sealed class Utf8String
	{
		public static Utf8String EmptyString = new Utf8String();

		public int Length { get; private set; }

		public byte[] Bytes { get; private set; }

		private string Utf16
		{
			get
			{
				if (this.Length > 0)
				{
					return Encoding.UTF8.GetString(this.Bytes, 0, this.Length);
				}
				if (this.Bytes == null)
				{
					throw new Exception("Bytes array is null.");
				}
				if (this.Bytes.Length == 0 || this.Bytes[this.Bytes.Length - 1] != 0)
				{
					throw new Exception("Bytes array is not null terminated.");
				}
				return "";
			}
			set
			{
				if (value != null)
				{
					this.Bytes = new byte[Encoding.UTF8.GetMaxByteCount(value.Length) + 1];
					this.Length = Encoding.UTF8.GetBytes(value, 0, value.Length, this.Bytes, 0);
					return;
				}
				this.Length = 0;
			}
		}

		public Utf8String()
		{
			this.Length = 0;
		}

		public Utf8String(byte[] bytes)
		{
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes");
			}
			if (bytes.Length == 0 || bytes[bytes.Length - 1] != 0)
			{
				throw new ArgumentException("Argument is not null terminated.", "bytes");
			}
			this.Bytes = bytes;
			this.Length = this.Bytes.Length - 1;
		}

		public Utf8String(string value)
		{
			this.Utf16 = value;
		}

		public byte this[int index]
		{
			get
			{
				return this.Bytes[index];
			}
			set
			{
				this.Bytes[index] = value;
			}
		}

		public static explicit operator Utf8String(byte[] bytes)
		{
			return new Utf8String(bytes);
		}

		public static explicit operator byte[](Utf8String u8str)
		{
			return u8str.Bytes;
		}

		public static implicit operator Utf8String(string str)
		{
			return new Utf8String(str);
		}

		public static implicit operator string(Utf8String u8str)
		{
			if (u8str != null)
			{
				return u8str.ToString();
			}
			return null;
		}

		public static Utf8String operator +(Utf8String left, Utf8String right)
		{
			byte[] array = new byte[left.Length + right.Length + 1];
			Buffer.BlockCopy(left.Bytes, 0, array, 0, left.Length);
			Buffer.BlockCopy(right.Bytes, 0, array, left.Length, right.Length + 1);
			return new Utf8String(array);
		}

		public static bool operator ==(Utf8String left, Utf8String right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		public static bool operator !=(Utf8String left, Utf8String right)
		{
			return !(left == right);
		}

		public override bool Equals(object obj)
		{
			Utf8String utf8String = obj as Utf8String;
			if (utf8String == null)
			{
				return false;
			}
			if (this == utf8String)
			{
				return true;
			}
			if (this.Length != utf8String.Length)
			{
				return false;
			}
			for (int i = 0; i < this.Length; i++)
			{
				if (this[i] != utf8String[i])
				{
					return false;
				}
			}
			return true;
		}

		public override string ToString()
		{
			return this.Utf16;
		}

		public override int GetHashCode()
		{
			return this.ToString().GetHashCode();
		}
	}
}
