using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTC
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct RoomStatisticsUpdatedInfoInternal : ICallbackInfoInternal, IGettable<RoomStatisticsUpdatedInfo>, ISettable<RoomStatisticsUpdatedInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_Statistic;

		public object ClientData
		{
			get
			{
				object obj;
				Helper.Get(this.m_ClientData, out obj);
				return obj;
			}
			set
			{
				Helper.Set(value, ref this.m_ClientData);
			}
		}

		public IntPtr ClientDataAddress
		{
			get
			{
				return this.m_ClientData;
			}
		}

		public ProductUserId LocalUserId
		{
			get
			{
				ProductUserId productUserId;
				Helper.Get<ProductUserId>(this.m_LocalUserId, out productUserId);
				return productUserId;
			}
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public Utf8String RoomName
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_RoomName, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_RoomName);
			}
		}

		public Utf8String Statistic
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_Statistic, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_Statistic);
			}
		}

		public void Set(ref RoomStatisticsUpdatedInfo other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.RoomName = other.RoomName;
			this.Statistic = other.Statistic;
		}

		public void Set(ref RoomStatisticsUpdatedInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.LocalUserId = other.Value.LocalUserId;
				this.RoomName = other.Value.RoomName;
				this.Statistic = other.Value.Statistic;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_RoomName);
			Helper.Dispose(ref this.m_Statistic);
		}

		public void Get(out RoomStatisticsUpdatedInfo output)
		{
			output = default(RoomStatisticsUpdatedInfo);
			output.Set(ref this);
		}
	}
}
