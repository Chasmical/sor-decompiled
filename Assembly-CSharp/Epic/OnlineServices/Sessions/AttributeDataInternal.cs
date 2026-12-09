using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct AttributeDataInternal : IGettable<AttributeData>, ISettable<AttributeData>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Key;

		private AttributeDataValueInternal m_Value;

		public Utf8String Key
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Key, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Key);
			}
		}

		public AttributeDataValue Value
		{
			get
			{
				AttributeDataValue attributeDataValue;
				Helper.Get<AttributeDataValueInternal, AttributeDataValue>(ref this.m_Value, out attributeDataValue);
				return attributeDataValue;
			}
			set
			{
				Helper.Set<AttributeDataValue, AttributeDataValueInternal>(ref value, ref this.m_Value);
			}
		}

		public void Set(ref AttributeData other)
		{
			this.m_ApiVersion = 1;
			this.Key = other.Key;
			this.Value = other.Value;
		}

		public void Set(ref AttributeData? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Key = other.Value.Key;
				this.Value = other.Value.Value;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Key);
			Helper.Dispose<AttributeDataValueInternal>(ref this.m_Value);
		}

		public void Get(out AttributeData output)
		{
			output = default(AttributeData);
			output.Set(ref this);
		}
	}
}
