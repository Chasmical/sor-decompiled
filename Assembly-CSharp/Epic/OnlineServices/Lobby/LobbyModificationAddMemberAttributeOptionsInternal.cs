using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LobbyModificationAddMemberAttributeOptionsInternal : ISettable<LobbyModificationAddMemberAttributeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Attribute;

		private LobbyAttributeVisibility m_Visibility;

		public AttributeData? Attribute
		{
			set
			{
				Helper.Set<AttributeData, AttributeDataInternal>(ref value, ref this.m_Attribute);
			}
		}

		public LobbyAttributeVisibility Visibility
		{
			set
			{
				this.m_Visibility = value;
			}
		}

		public void Set(ref LobbyModificationAddMemberAttributeOptions other)
		{
			this.m_ApiVersion = 2;
			this.Attribute = other.Attribute;
			this.Visibility = other.Visibility;
		}

		public void Set(ref LobbyModificationAddMemberAttributeOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.Attribute = other.Value.Attribute;
				this.Visibility = other.Value.Visibility;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Attribute);
		}
	}
}
