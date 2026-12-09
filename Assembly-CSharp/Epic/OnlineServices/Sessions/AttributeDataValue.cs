using System;

namespace Epic.OnlineServices.Sessions
{
	public struct AttributeDataValue
	{
		private long? m_AsInt64;

		private double? m_AsDouble;

		private bool? m_AsBool;

		private Utf8String m_AsUtf8;

		private AttributeType m_ValueType;

		public long? AsInt64
		{
			get
			{
				long? num;
				Helper.Get<long?, AttributeType>(this.m_AsInt64, out num, this.m_ValueType, AttributeType.Int64);
				return num;
			}
			set
			{
				Helper.Set<long?, AttributeType>(value, ref this.m_AsInt64, AttributeType.Int64, ref this.m_ValueType, null);
			}
		}

		public double? AsDouble
		{
			get
			{
				double? num;
				Helper.Get<double?, AttributeType>(this.m_AsDouble, out num, this.m_ValueType, AttributeType.Double);
				return num;
			}
			set
			{
				Helper.Set<double?, AttributeType>(value, ref this.m_AsDouble, AttributeType.Double, ref this.m_ValueType, null);
			}
		}

		public bool? AsBool
		{
			get
			{
				bool? flag;
				Helper.Get<bool?, AttributeType>(this.m_AsBool, out flag, this.m_ValueType, AttributeType.Boolean);
				return flag;
			}
			set
			{
				Helper.Set<bool?, AttributeType>(value, ref this.m_AsBool, AttributeType.Boolean, ref this.m_ValueType, null);
			}
		}

		public Utf8String AsUtf8
		{
			get
			{
				Utf8String utf8String;
				Helper.Get<Utf8String, AttributeType>(this.m_AsUtf8, out utf8String, this.m_ValueType, AttributeType.String);
				return utf8String;
			}
			set
			{
				Helper.Set<Utf8String, AttributeType>(value, ref this.m_AsUtf8, AttributeType.String, ref this.m_ValueType, null);
			}
		}

		public AttributeType ValueType
		{
			get
			{
				return this.m_ValueType;
			}
			private set
			{
				this.m_ValueType = value;
			}
		}

		public static implicit operator AttributeDataValue(long value)
		{
			return new AttributeDataValue
			{
				AsInt64 = new long?(value)
			};
		}

		public static implicit operator AttributeDataValue(double value)
		{
			return new AttributeDataValue
			{
				AsDouble = new double?(value)
			};
		}

		public static implicit operator AttributeDataValue(bool value)
		{
			return new AttributeDataValue
			{
				AsBool = new bool?(value)
			};
		}

		public static implicit operator AttributeDataValue(Utf8String value)
		{
			return new AttributeDataValue
			{
				AsUtf8 = value
			};
		}

		public static implicit operator AttributeDataValue(string value)
		{
			return new AttributeDataValue
			{
				AsUtf8 = value
			};
		}

		internal void Set(ref AttributeDataValueInternal other)
		{
			this.AsInt64 = other.AsInt64;
			this.AsDouble = other.AsDouble;
			this.AsBool = other.AsBool;
			this.AsUtf8 = other.AsUtf8;
		}
	}
}
