using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct AttributeInternal : IGettable<Attribute>, ISettable<Attribute>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Data;

		private LobbyAttributeVisibility m_Visibility;

		public AttributeData? Data
		{
			get
			{
				AttributeData? attributeData;
				Helper.Get<AttributeDataInternal, AttributeData>(this.m_Data, out attributeData);
				return attributeData;
			}
			set
			{
				Helper.Set<AttributeData, AttributeDataInternal>(ref value, ref this.m_Data);
			}
		}

		public LobbyAttributeVisibility Visibility
		{
			get
			{
				return this.m_Visibility;
			}
			set
			{
				this.m_Visibility = value;
			}
		}

		public void Set(ref Attribute other)
		{
			this.m_ApiVersion = 1;
			this.Data = other.Data;
			this.Visibility = other.Visibility;
		}

		public void Set(ref Attribute? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Data = other.Value.Data;
				this.Visibility = other.Value.Visibility;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Data);
		}

		public void Get(out Attribute output)
		{
			output = default(Attribute);
			output.Set(ref this);
		}
	}
}
