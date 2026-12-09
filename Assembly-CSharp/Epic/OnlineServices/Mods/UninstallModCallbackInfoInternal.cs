using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Mods
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct UninstallModCallbackInfoInternal : ICallbackInfoInternal, IGettable<UninstallModCallbackInfo>, ISettable<UninstallModCallbackInfo>, IDisposable
	{
		private Result m_ResultCode;

		private IntPtr m_LocalUserId;

		private IntPtr m_ClientData;

		private IntPtr m_Mod;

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

		public EpicAccountId LocalUserId
		{
			get
			{
				EpicAccountId epicAccountId;
				Helper.Get<EpicAccountId>(this.m_LocalUserId, out epicAccountId);
				return epicAccountId;
			}
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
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

		public ModIdentifier? Mod
		{
			get
			{
				ModIdentifier? modIdentifier;
				Helper.Get<ModIdentifierInternal, ModIdentifier>(this.m_Mod, out modIdentifier);
				return modIdentifier;
			}
			set
			{
				Helper.Set<ModIdentifier, ModIdentifierInternal>(ref value, ref this.m_Mod);
			}
		}

		public void Set(ref UninstallModCallbackInfo other)
		{
			this.ResultCode = other.ResultCode;
			this.LocalUserId = other.LocalUserId;
			this.ClientData = other.ClientData;
			this.Mod = other.Mod;
		}

		public void Set(ref UninstallModCallbackInfo? other)
		{
			if (other != null)
			{
				this.ResultCode = other.Value.ResultCode;
				this.LocalUserId = other.Value.LocalUserId;
				this.ClientData = other.Value.ClientData;
				this.Mod = other.Value.Mod;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_ClientData);
			Helper.Dispose(ref this.m_Mod);
		}

		public void Get(out UninstallModCallbackInfo output)
		{
			output = default(UninstallModCallbackInfo);
			output.Set(ref this);
		}
	}
}
