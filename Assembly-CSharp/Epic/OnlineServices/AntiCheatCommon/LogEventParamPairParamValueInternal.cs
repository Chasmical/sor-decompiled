using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	[StructLayout(LayoutKind.Explicit, Pack = 8)]
	internal struct LogEventParamPairParamValueInternal : IGettable<LogEventParamPairParamValue>, ISettable<LogEventParamPairParamValue>, IDisposable
	{
		[FieldOffset(0)]
		private AntiCheatCommonEventParamType m_ParamValueType;

		[FieldOffset(8)]
		private IntPtr m_ClientHandle;

		[FieldOffset(8)]
		private IntPtr m_String;

		[FieldOffset(8)]
		private uint m_UInt32;

		[FieldOffset(8)]
		private int m_Int32;

		[FieldOffset(8)]
		private ulong m_UInt64;

		[FieldOffset(8)]
		private long m_Int64;

		[FieldOffset(8)]
		private Vec3fInternal m_Vec3f;

		[FieldOffset(8)]
		private QuatInternal m_Quat;

		[FieldOffset(8)]
		private float m_Float;

		public IntPtr? ClientHandle
		{
			get
			{
				IntPtr? intPtr;
				Helper.Get<AntiCheatCommonEventParamType>(this.m_ClientHandle, out intPtr, this.m_ParamValueType, AntiCheatCommonEventParamType.ClientHandle);
				return intPtr;
			}
			set
			{
				Helper.Set<IntPtr, AntiCheatCommonEventParamType>(value, ref this.m_ClientHandle, AntiCheatCommonEventParamType.ClientHandle, ref this.m_ParamValueType, this);
			}
		}

		public Utf8String String
		{
			get
			{
				Utf8String utf8String;
				Helper.Get<AntiCheatCommonEventParamType>(this.m_String, out utf8String, this.m_ParamValueType, AntiCheatCommonEventParamType.String);
				return utf8String;
			}
			set
			{
				Helper.Set<AntiCheatCommonEventParamType>(value, ref this.m_String, AntiCheatCommonEventParamType.String, ref this.m_ParamValueType, this);
			}
		}

		public uint? UInt32
		{
			get
			{
				uint? num;
				Helper.Get<uint, AntiCheatCommonEventParamType>(this.m_UInt32, out num, this.m_ParamValueType, AntiCheatCommonEventParamType.UInt32);
				return num;
			}
			set
			{
				Helper.Set<uint, AntiCheatCommonEventParamType>(value, ref this.m_UInt32, AntiCheatCommonEventParamType.UInt32, ref this.m_ParamValueType, this);
			}
		}

		public int? Int32
		{
			get
			{
				int? num;
				Helper.Get<int, AntiCheatCommonEventParamType>(this.m_Int32, out num, this.m_ParamValueType, AntiCheatCommonEventParamType.Int32);
				return num;
			}
			set
			{
				Helper.Set<int, AntiCheatCommonEventParamType>(value, ref this.m_Int32, AntiCheatCommonEventParamType.Int32, ref this.m_ParamValueType, this);
			}
		}

		public ulong? UInt64
		{
			get
			{
				ulong? num;
				Helper.Get<ulong, AntiCheatCommonEventParamType>(this.m_UInt64, out num, this.m_ParamValueType, AntiCheatCommonEventParamType.UInt64);
				return num;
			}
			set
			{
				Helper.Set<ulong, AntiCheatCommonEventParamType>(value, ref this.m_UInt64, AntiCheatCommonEventParamType.UInt64, ref this.m_ParamValueType, this);
			}
		}

		public long? Int64
		{
			get
			{
				long? num;
				Helper.Get<long, AntiCheatCommonEventParamType>(this.m_Int64, out num, this.m_ParamValueType, AntiCheatCommonEventParamType.Int64);
				return num;
			}
			set
			{
				Helper.Set<long, AntiCheatCommonEventParamType>(value, ref this.m_Int64, AntiCheatCommonEventParamType.Int64, ref this.m_ParamValueType, this);
			}
		}

		public Vec3f Vec3f
		{
			get
			{
				Vec3f vec3f;
				Helper.Get<Vec3fInternal, Vec3f, AntiCheatCommonEventParamType>(ref this.m_Vec3f, out vec3f, this.m_ParamValueType, AntiCheatCommonEventParamType.Vector3f);
				return vec3f;
			}
			set
			{
				Helper.Set<Vec3f, AntiCheatCommonEventParamType, Vec3fInternal>(ref value, ref this.m_Vec3f, AntiCheatCommonEventParamType.Vector3f, ref this.m_ParamValueType, this);
			}
		}

		public Quat Quat
		{
			get
			{
				Quat quat;
				Helper.Get<QuatInternal, Quat, AntiCheatCommonEventParamType>(ref this.m_Quat, out quat, this.m_ParamValueType, AntiCheatCommonEventParamType.Quat);
				return quat;
			}
			set
			{
				Helper.Set<Quat, AntiCheatCommonEventParamType, QuatInternal>(ref value, ref this.m_Quat, AntiCheatCommonEventParamType.Quat, ref this.m_ParamValueType, this);
			}
		}

		public float? Float
		{
			get
			{
				float? num;
				Helper.Get<float, AntiCheatCommonEventParamType>(this.m_Float, out num, this.m_ParamValueType, AntiCheatCommonEventParamType.Float);
				return num;
			}
			set
			{
				Helper.Set<float, AntiCheatCommonEventParamType>(value, ref this.m_Float, AntiCheatCommonEventParamType.Float, ref this.m_ParamValueType, this);
			}
		}

		public void Set(ref LogEventParamPairParamValue other)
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

		public void Set(ref LogEventParamPairParamValue? other)
		{
			if (other != null)
			{
				this.ClientHandle = other.Value.ClientHandle;
				this.String = other.Value.String;
				this.UInt32 = other.Value.UInt32;
				this.Int32 = other.Value.Int32;
				this.UInt64 = other.Value.UInt64;
				this.Int64 = other.Value.Int64;
				this.Vec3f = other.Value.Vec3f;
				this.Quat = other.Value.Quat;
				this.Float = other.Value.Float;
			}
		}

		public void Dispose()
		{
			Helper.Dispose<AntiCheatCommonEventParamType>(ref this.m_ClientHandle, this.m_ParamValueType, AntiCheatCommonEventParamType.ClientHandle);
			Helper.Dispose<AntiCheatCommonEventParamType>(ref this.m_String, this.m_ParamValueType, AntiCheatCommonEventParamType.String);
			Helper.Dispose<Vec3fInternal>(ref this.m_Vec3f);
			Helper.Dispose<QuatInternal>(ref this.m_Quat);
		}

		public void Get(out LogEventParamPairParamValue output)
		{
			output = default(LogEventParamPairParamValue);
			output.Set(ref this);
		}
	}
}
