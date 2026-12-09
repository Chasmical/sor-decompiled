using System;

namespace Epic.OnlineServices
{
	public abstract class Handle : IEquatable<Handle>, IFormattable
	{
		public IntPtr InnerHandle { get; internal set; }

		public Handle()
		{
		}

		public Handle(IntPtr innerHandle)
		{
			this.InnerHandle = innerHandle;
		}

		public static bool operator ==(Handle left, Handle right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		public static bool operator !=(Handle left, Handle right)
		{
			return !(left == right);
		}

		public override bool Equals(object obj)
		{
			return this.Equals(obj as Handle);
		}

		public override int GetHashCode()
		{
			return (int)(65536L + this.InnerHandle.ToInt64());
		}

		public bool Equals(Handle other)
		{
			return other != null && (this == other || (!(base.GetType() != other.GetType()) && this.InnerHandle == other.InnerHandle));
		}

		public override string ToString()
		{
			return this.InnerHandle.ToString();
		}

		public virtual string ToString(string format, IFormatProvider formatProvider)
		{
			if (format != null)
			{
				return this.InnerHandle.ToString(format);
			}
			return this.InnerHandle.ToString();
		}
	}
}
