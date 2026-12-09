using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Sessions
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct RegisterPlayersCallbackInfoInternal : ICallbackInfoInternal, IGettable<RegisterPlayersCallbackInfo>, ISettable<RegisterPlayersCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_ClientData;

		private IntPtr m_RegisteredPlayers;

		private uint m_RegisteredPlayersCount;

		private IntPtr m_SanctionedPlayers;

		private uint m_SanctionedPlayersCount;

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

		public ProductUserId[] RegisteredPlayers
		{
			get
			{
				ProductUserId[] array;
				Helper.GetHandle<ProductUserId>(this.m_RegisteredPlayers, out array, this.m_RegisteredPlayersCount);
				return array;
			}
			set
			{
				Helper.Set<ProductUserId>(value, ref this.m_RegisteredPlayers, out this.m_RegisteredPlayersCount);
			}
		}

		public ProductUserId[] SanctionedPlayers
		{
			get
			{
				ProductUserId[] array;
				Helper.GetHandle<ProductUserId>(this.m_SanctionedPlayers, out array, this.m_SanctionedPlayersCount);
				return array;
			}
			set
			{
				Helper.Set<ProductUserId>(value, ref this.m_SanctionedPlayers, out this.m_SanctionedPlayersCount);
			}
		}

		public void Set(ref RegisterPlayersCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.ClientData = other.ClientData;
			this.RegisteredPlayers = other.RegisteredPlayers;
			this.SanctionedPlayers = other.SanctionedPlayers;
		}

		public void Set(ref RegisterPlayersCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.ClientData = other.Value.ClientData;
				this.RegisteredPlayers = other.Value.RegisteredPlayers;
				this.SanctionedPlayers = other.Value.SanctionedPlayers;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_RegisteredPlayers);
			Helper.Dispose(ref this.m_SanctionedPlayers);
		}

		public void Get(out RegisterPlayersCallbackInfo output)
		{
			output = default(RegisterPlayersCallbackInfo);
			output.Set(ref this);
		}
	}
}
