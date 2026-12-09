using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Explicit, Pack = 8)]
	internal struct AttributeDataValueInternal : IGettable<AttributeDataValue>, ISettable<AttributeDataValue>, IDisposable
	{
		[FieldOffset(0)]
		private long m_AsInt64;

		[FieldOffset(0)]
		private double m_AsDouble;

		[FieldOffset(0)]
		private int m_AsBool;

		[FieldOffset(0)]
		private IntPtr m_AsUtf8;

		[FieldOffset(8)]
		private AttributeType m_ValueType;

		public long? AsInt64
		{
			get
			{
				long? num;
				Helper.Get<long, AttributeType>(this.m_AsInt64, out num, this.m_ValueType, AttributeType.Int64);
				return num;
			}
			set
			{
				Helper.Set<long, AttributeType>(value, ref this.m_AsInt64, AttributeType.Int64, ref this.m_ValueType, this);
			}
		}

		public double? AsDouble
		{
			get
			{
				double? num;
				Helper.Get<double, AttributeType>(this.m_AsDouble, out num, this.m_ValueType, AttributeType.Double);
				return num;
			}
			set
			{
				Helper.Set<double, AttributeType>(value, ref this.m_AsDouble, AttributeType.Double, ref this.m_ValueType, this);
			}
		}

		public bool? AsBool
		{
			get
			{
				bool? flag;
				Helper.Get<AttributeType>(this.m_AsBool, out flag, this.m_ValueType, AttributeType.Boolean);
				return flag;
			}
			set
			{
				Helper.Set<AttributeType>(value, ref this.m_AsBool, AttributeType.Boolean, ref this.m_ValueType, this);
			}
		}

		public Utf8String AsUtf8
		{
			get
			{
				Utf8String utf8String;
				Helper.Get<AttributeType>(this.m_AsUtf8, out utf8String, this.m_ValueType, AttributeType.String);
				return utf8String;
			}
			set
			{
				Helper.Set<AttributeType>(value, ref this.m_AsUtf8, AttributeType.String, ref this.m_ValueType, this);
			}
		}

		public void Set(ref AttributeDataValue other)
		{
			this.AsInt64 = other.AsInt64;
			this.AsDouble = other.AsDouble;
			this.AsBool = other.AsBool;
			this.AsUtf8 = other.AsUtf8;
		}

		public void Set(ref AttributeDataValue? other)
		{
			if (other != null)
			{
				this.AsInt64 = other.Value.AsInt64;
				this.AsDouble = other.Value.AsDouble;
				this.AsBool = other.Value.AsBool;
				this.AsUtf8 = other.Value.AsUtf8;
			}
		}

		public void Dispose()
		{
			Helper.Dispose<AttributeType>(ref this.m_AsUtf8, this.m_ValueType, AttributeType.String);
		}

		public void Get(out AttributeDataValue output)
		{
			output = default(AttributeDataValue);
			output.Set(ref this);
		}
	}
}
