using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAdmin
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QueryJoinRoomTokenOptionsInternal : ISettable<QueryJoinRoomTokenOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_TargetUserIds;

		private uint m_TargetUserIdsCount;

		private IntPtr m_TargetUserIpAddresses;

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public Utf8String RoomName
		{
			set
			{
				Helper.Set(value, ref this.m_RoomName);
			}
		}

		public ProductUserId[] TargetUserIds
		{
			set
			{
				Helper.Set<ProductUserId>(value, ref this.m_TargetUserIds, out this.m_TargetUserIdsCount);
			}
		}

		public Utf8String TargetUserIpAddresses
		{
			set
			{
				Helper.Set(value, ref this.m_TargetUserIpAddresses);
			}
		}

		public void Set(ref QueryJoinRoomTokenOptions other)
		{
			this.m_ApiVersion = 2;
			this.LocalUserId = other.LocalUserId;
			this.RoomName = other.RoomName;
			this.TargetUserIds = other.TargetUserIds;
			this.TargetUserIpAddresses = other.TargetUserIpAddresses;
		}

		public void Set(ref QueryJoinRoomTokenOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.LocalUserId = other.Value.LocalUserId;
				this.RoomName = other.Value.RoomName;
				this.TargetUserIds = other.Value.TargetUserIds;
				this.TargetUserIpAddresses = other.Value.TargetUserIpAddresses;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_RoomName);
			Helper.Dispose(ref this.m_TargetUserIds);
			Helper.Dispose(ref this.m_TargetUserIpAddresses);
		}
	}
}
