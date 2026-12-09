using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.UI
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct OnDisplaySettingsUpdatedCallbackInfoInternal : ICallbackInfoInternal, IGettable<OnDisplaySettingsUpdatedCallbackInfo>, ISettable<OnDisplaySettingsUpdatedCallbackInfo>, IDisposable
	{
		private IntPtr m_ClientData;

		private int m_IsVisible;

		private int m_IsExclusiveInput;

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

		public bool IsVisible
		{
			get
			{
				bool flag;
				Helper.Get(this.m_IsVisible, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_IsVisible);
			}
		}

		public bool IsExclusiveInput
		{
			get
			{
				bool flag;
				Helper.Get(this.m_IsExclusiveInput, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_IsExclusiveInput);
			}
		}

		public void Set(ref OnDisplaySettingsUpdatedCallbackInfo other)
		{
			this.ClientData = other.ClientData;
			this.IsVisible = other.IsVisible;
			this.IsExclusiveInput = other.IsExclusiveInput;
		}

		public void Set(ref OnDisplaySettingsUpdatedCallbackInfo? other)
		{
			if (other != null)
			{
				this.ClientData = other.Value.ClientData;
				this.IsVisible = other.Value.IsVisible;
				this.IsExclusiveInput = other.Value.IsExclusiveInput;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_ClientData);
		}

		public void Get(out OnDisplaySettingsUpdatedCallbackInfo output)
		{
			output = default(OnDisplaySettingsUpdatedCallbackInfo);
			output.Set(ref this);
		}
	}
}
