using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.CustomInvites
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct RequestToJoinResponseReceivedCallbackInfoInternal : ICallbackInfoInternal, IGettable<RequestToJoinResponseReceivedCallbackInfo>, ISettable<RequestToJoinResponseReceivedCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private IntPtr m_FromUserId;

		private IntPtr m_ToUserId;

		private RequestToJoinResponse m_Response;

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

		public ProductUserId FromUserId
		{
			get
			{
				ProductUserId productUserId;
				Helper.Get<ProductUserId>(this.m_FromUserId, out productUserId);
				return productUserId;
			}
			set
			{
				Helper.Set(value, ref this.m_FromUserId);
			}
		}

		public ProductUserId ToUserId
		{
			get
			{
				ProductUserId productUserId;
				Helper.Get<ProductUserId>(this.m_ToUserId, out productUserId);
				return productUserId;
			}
			set
			{
				Helper.Set(value, ref this.m_ToUserId);
			}
		}

		public RequestToJoinResponse Response
		{
			get
			{
				return this.m_Response;
			}
			set
			{
				this.m_Response = value;
			}
		}

		public void Set(ref RequestToJoinResponseReceivedCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.FromUserId = other.FromUserId;
			this.ToUserId = other.ToUserId;
			this.Response = other.Response;
		}

		public void Set(ref RequestToJoinResponseReceivedCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.FromUserId = other.Value.FromUserId;
				this.ToUserId = other.Value.ToUserId;
				this.Response = other.Value.Response;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_FromUserId);
			Helper.Dispose(ref this.m_ToUserId);
		}

		public void Get(out RequestToJoinResponseReceivedCallbackInfo output)
		{
			output = default(RequestToJoinResponseReceivedCallbackInfo);
			output.Set(ref this);
		}
	}
}
