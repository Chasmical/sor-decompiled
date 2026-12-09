using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct LocalRTCOptionsInternal : IGettable<LocalRTCOptions>, ISettable<LocalRTCOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_Flags;

		private int m_UseManualAudioInput;

		private int m_UseManualAudioOutput;

		private int m_LocalAudioDeviceInputStartsMuted;

		public uint Flags
		{
			get
			{
				return this.m_Flags;
			}
			set
			{
				this.m_Flags = value;
			}
		}

		public bool UseManualAudioInput
		{
			get
			{
				bool flag;
				Helper.Get(this.m_UseManualAudioInput, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_UseManualAudioInput);
			}
		}

		public bool UseManualAudioOutput
		{
			get
			{
				bool flag;
				Helper.Get(this.m_UseManualAudioOutput, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_UseManualAudioOutput);
			}
		}

		public bool LocalAudioDeviceInputStartsMuted
		{
			get
			{
				bool flag;
				Helper.Get(this.m_LocalAudioDeviceInputStartsMuted, out flag);
				return flag;
			}
			set
			{
				Helper.Set(value, ref this.m_LocalAudioDeviceInputStartsMuted);
			}
		}

		public void Set(ref LocalRTCOptions other)
		{
			this.m_ApiVersion = 1;
			this.Flags = other.Flags;
			this.UseManualAudioInput = other.UseManualAudioInput;
			this.UseManualAudioOutput = other.UseManualAudioOutput;
			this.LocalAudioDeviceInputStartsMuted = other.LocalAudioDeviceInputStartsMuted;
		}

		public void Set(ref LocalRTCOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Flags = other.Value.Flags;
				this.UseManualAudioInput = other.Value.UseManualAudioInput;
				this.UseManualAudioOutput = other.Value.UseManualAudioOutput;
				this.LocalAudioDeviceInputStartsMuted = other.Value.LocalAudioDeviceInputStartsMuted;
			}
		}

		public void Dispose()
		{
		}

		public void Get(out LocalRTCOptions output)
		{
			output = default(LocalRTCOptions);
			output.Set(ref this);
		}
	}
}
