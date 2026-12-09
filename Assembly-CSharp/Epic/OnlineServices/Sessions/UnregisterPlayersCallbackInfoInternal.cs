using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct UnregisterPlayersCallbackInfoInternal : ICallbackInfoInternal, IGettable<UnregisterPlayersCallbackInfo>, ISettable<UnregisterPlayersCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_UnregisteredPlayers;

		private uint m_UnregisteredPlayersCount;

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

		public ProductUserId[] UnregisteredPlayers
		{
			get
			{
				ProductUserId[] array;
				Helper.GetHandle<ProductUserId>(this.m_UnregisteredPlayers, out array, this.m_UnregisteredPlayersCount);
				return array;
			}
			set
			{
				Helper.Set<ProductUserId>(value, ref this.m_UnregisteredPlayers, out this.m_UnregisteredPlayersCount);
			}
		}

		public void Set(ref UnregisterPlayersCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.UnregisteredPlayers = other.UnregisteredPlayers;
		}

		public void Set(ref UnregisterPlayersCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.UnregisteredPlayers = other.Value.UnregisteredPlayers;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_UnregisteredPlayers);
		}

		public void Get(out UnregisterPlayersCallbackInfo output)
		{
			output = default(UnregisterPlayersCallbackInfo);
			output.Set(ref this);
		}
	}
}
