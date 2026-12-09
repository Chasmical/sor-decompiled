using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAdmin
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct QueryJoinRoomTokenCompleteCallbackInfoInternal : ICallbackInfoInternal, IGettable<QueryJoinRoomTokenCompleteCallbackInfo>, ISettable<QueryJoinRoomTokenCompleteCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_RoomName;

		private IntPtr m_ClientBaseUrl;

		private uint m_QueryId;

		private uint m_TokenCount;

		public Result ResultCode
		{
			get
			{
				return this.m_ResultCode;
			}
			set
			{
				this.m_ResultCode = value;
			}
		}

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

		public Utf8String ClientBaseUrl
		{
			get
			{
				Utf8String utf8String;
				Helper.Get(this.m_ClientBaseUrl, out utf8String);
				return utf8String;
			}
			set
			{
				Helper.Set(value, ref this.m_ClientBaseUrl);
			}
		}

		public uint QueryId
		{
			get
			{
				return this.m_QueryId;
			}
			set
			{
				this.m_QueryId = value;
			}
		}

		public uint TokenCount
		{
			get
			{
				return this.m_TokenCount;
			}
			set
			{
				this.m_TokenCount = value;
			}
		}

		public void Set(ref QueryJoinRoomTokenCompleteCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.RoomName = other.RoomName;
			this.ClientBaseUrl = other.ClientBaseUrl;
			this.QueryId = other.QueryId;
			this.TokenCount = other.TokenCount;
		}

		public void Set(ref QueryJoinRoomTokenCompleteCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.RoomName = other.Value.RoomName;
				this.ClientBaseUrl = other.Value.ClientBaseUrl;
				this.QueryId = other.Value.QueryId;
				this.TokenCount = other.Value.TokenCount;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_RoomName);
			Helper.Dispose(ref this.m_ClientBaseUrl);
		}

		public void Get(out QueryJoinRoomTokenCompleteCallbackInfo output)
		{
			output = default(QueryJoinRoomTokenCompleteCallbackInfo);
			output.Set(ref this);
		}
	}
}
