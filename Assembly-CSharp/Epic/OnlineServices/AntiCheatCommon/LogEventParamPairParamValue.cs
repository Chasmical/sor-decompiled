using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogEventParamPairParamValue
	{
		private AntiCheatCommonEventParamType m_ParamValueType;

		private IntPtr? m_ClientHandle;

		private Utf8String m_String;

		private uint? m_UInt32;

		private int? m_Int32;

		private ulong? m_UInt64;

		private long? m_Int64;

		private Vec3f m_Vec3f;

		private Quat m_Quat;

		private float? m_Float;

		public AntiCheatCommonEventParamType ParamValueType
		{
			get
			{
				return this.m_ParamValueType;
			}
			private set
			{
				this.m_ParamValueType = value;
			}
		}

		public IntPtr? ClientHandle
		{
			get
			{
				IntPtr? intPtr;
				Helper.Get<IntPtr?, AntiCheatCommonEventParamType>(this.m_ClientHandle, out intPtr, this.m_ParamValueType, AntiCheatCommonEventParamType.ClientHandle);
				return intPtr;
			}
			set
			{
				Helper.Set<IntPtr?, AntiCheatCommonEventParamType>(value, ref this.m_ClientHandle, AntiCheatCommonEventParamType.ClientHandle, ref this.m_ParamValueType, null);
			}
		}

		public Utf8String String
		{
			get
			{
				Utf8String utf8String;
				Helper.Get<Utf8String, AntiCheatCommonEventParamType>(this.m_String, out utf8String, this.m_ParamValueType, AntiCheatCommonEventParamType.String);
				return utf8String;
			}
			set
			{
				Helper.Set<Utf8String, AntiCheatCommonEventParamType>(value, ref this.m_String, AntiCheatCommonEventParamType.String, ref this.m_ParamValueType, null);
			}
		}

		public uint? UInt32
		{
			get
			{
				uint? num;
				Helper.Get<uint?, AntiCheatCommonEventParamType>(this.m_UInt32, out num, this.m_ParamValueType, AntiCheatCommonEventParamType.UInt32);
				return num;
			}
			set
			{
				Helper.Set<uint?, AntiCheatCommonEventParamType>(value, ref this.m_UInt32, AntiCheatCommonEventParamType.UInt32, ref this.m_ParamValueType, null);
			}
		}

		public int? Int32
		{
			get
			{
				int? num;
				Helper.Get<int?, AntiCheatCommonEventParamType>(this.m_Int32, out num, this.m_ParamValueType, AntiCheatCommonEventParamType.Int32);
				return num;
			}
			set
			{
				Helper.Set<int?, AntiCheatCommonEventParamType>(value, ref this.m_Int32, AntiCheatCommonEventParamType.Int32, ref this.m_ParamValueType, null);
			}
		}

		public ulong? UInt64
		{
			get
			{
				ulong? num;
				Helper.Get<ulong?, AntiCheatCommonEventParamType>(this.m_UInt64, out num, this.m_ParamValueType, AntiCheatCommonEventParamType.UInt64);
				return num;
			}
			set
			{
				Helper.Set<ulong?, AntiCheatCommonEventParamType>(value, ref this.m_UInt64, AntiCheatCommonEventParamType.UInt64, ref this.m_ParamValueType, null);
			}
		}

		public long? Int64
		{
			get
			{
				long? num;
				Helper.Get<long?, AntiCheatCommonEventParamType>(this.m_Int64, out num, this.m_ParamValueType, AntiCheatCommonEventParamType.Int64);
				return num;
			}
			set
			{
				Helper.Set<long?, AntiCheatCommonEventParamType>(value, ref this.m_Int64, AntiCheatCommonEventParamType.Int64, ref this.m_ParamValueType, null);
			}
		}

		public Vec3f Vec3f
		{
			get
			{
				Vec3f vec3f;
				Helper.Get<Vec3f, AntiCheatCommonEventParamType>(this.m_Vec3f, out vec3f, this.m_ParamValueType, AntiCheatCommonEventParamType.Vector3f);
				return vec3f;
			}
			set
			{
				Helper.Set<Vec3f, AntiCheatCommonEventParamType>(value, ref this.m_Vec3f, AntiCheatCommonEventParamType.Vector3f, ref this.m_ParamValueType, null);
			}
		}

		public Quat Quat
		{
			get
			{
				Quat quat;
				Helper.Get<Quat, AntiCheatCommonEventParamType>(this.m_Quat, out quat, this.m_ParamValueType, AntiCheatCommonEventParamType.Quat);
				return quat;
			}
			set
			{
				Helper.Set<Quat, AntiCheatCommonEventParamType>(value, ref this.m_Quat, AntiCheatCommonEventParamType.Quat, ref this.m_ParamValueType, null);
			}
		}

		public float? Float
		{
			get
			{
				float? num;
				Helper.Get<float?, AntiCheatCommonEventParamType>(this.m_Float, out num, this.m_ParamValueType, AntiCheatCommonEventParamType.Float);
				return num;
			}
			set
			{
				Helper.Set<float?, AntiCheatCommonEventParamType>(value, ref this.m_Float, AntiCheatCommonEventParamType.Float, ref this.m_ParamValueType, null);
			}
		}

		public static implicit operator LogEventParamPairParamValue(IntPtr value)
		{
			return new LogEventParamPairParamValue
			{
				ClientHandle = new IntPtr?(value)
			};
		}

		public static implicit operator LogEventParamPairParamValue(Utf8String value)
		{
			return new LogEventParamPairParamValue
			{
				String = value
			};
		}

		public static implicit operator LogEventParamPairParamValue(string value)
		{
			return new LogEventParamPairParamValue
			{
				String = value
			};
		}

		public static implicit operator LogEventParamPairParamValue(uint value)
		{
			return new LogEventParamPairParamValue
			{
				UInt32 = new uint?(value)
			};
		}

		public static implicit operator LogEventParamPairParamValue(int value)
		{
			return new LogEventParamPairParamValue
			{
				Int32 = new int?(value)
			};
		}

		public static implicit operator LogEventParamPairParamValue(ulong value)
		{
			return new LogEventParamPairParamValue
			{
				UInt64 = new ulong?(value)
			};
		}

		public static implicit operator LogEventParamPairParamValue(long value)
		{
			return new LogEventParamPairParamValue
			{
				Int64 = new long?(value)
			};
		}

		public static implicit operator LogEventParamPairParamValue(Vec3f value)
		{
			return new LogEventParamPairParamValue
			{
				Vec3f = value
			};
		}

		public static implicit operator LogEventParamPairParamValue(Quat value)
		{
			return new LogEventParamPairParamValue
			{
				Quat = value
			};
		}

		public static implicit operator LogEventParamPairParamValue(float value)
		{
			return new LogEventParamPairParamValue
			{
				Float = new float?(value)
			};
		}

		internal void Set(ref LogEventParamPairParamValueInternal other)
		{
			this.ClientHandle = other.ClientHandle;
			this.String = other.String;
			this.UInt32 = other.UInt32;
			this.Int32 = other.Int32;
			this.UInt64 = other.UInt64;
			this.Int64 = other.Int64;
			this.Vec3f = other.Vec3f;
			this.Quat = other.Quat;
			this.Float = other.Float;
		}
	}
}
